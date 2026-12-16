using System;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Sockets;
using Microsoft.Extensions.Logging;
using CryptoCom.Net.Interfaces.Clients.ExchangeApi;
using CryptoCom.Net.Objects.Models;
using CryptoCom.Net.Objects.Options;
using CryptoCom.Net.Objects.Sockets.Subscriptions;
using CryptoExchange.Net;
using System.Collections.Generic;
using System.Linq;
using CryptoCom.Net.Objects.Internal;
using CryptoCom.Net.Enums;
using CryptoCom.Net.Objects.Sockets;
using CryptoCom.Net.Objects;
using System.Net.WebSockets;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoCom.Net.Clients.MessageHandlers;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Interfaces;

namespace CryptoCom.Net.Clients.ExchangeApi
{
    /// <summary>
    /// Client providing access to the CryptoCom Exchange websocket Api
    /// </summary>
    internal partial class CryptoComSocketClientExchangeApi : SocketApiClient<CryptoComEnvironment, CryptoComAuthenticationProvider, CryptoComCredentials>, ICryptoComSocketClientExchangeApi
    {
        #region fields
        private readonly Lazy<CryptoComSocketClientExchangeSharedApi> _sharedApi;
        protected override ErrorMapping ErrorMapping => CryptoComErrors.Errors;

        #endregion

        #region constructor/destructor

        /// <summary>
        /// ctor
        /// </summary>
        internal CryptoComSocketClientExchangeApi(ILoggerFactory? loggerFactory, CryptoComSocketOptions options) :
            base(loggerFactory, CryptoComExchange.Metadata.Id, options.Environment.SocketClientAddress!, options, options.ExchangeOptions)
        {
            _sharedApi = new(() => new CryptoComSocketClientExchangeSharedApi(this));

            MessageSendSizeLimit = 4000;
            RateLimiter = CryptoComExchange.RateLimiter.Socket;

            AddSystemSubscription(new CryptoComHeartBeatSubscription(_logger));
        }
        #endregion

        #region Subscriptions

        protected override bool ConnectionCanBeUsedFor(SocketConnection connection, string address, bool authenticated, IMessageProcessor? processor, string? topic = null)
        {
            if (!base.ConnectionCanBeUsedFor(connection, address, authenticated, processor, topic))
                return false;

            if (topic != "book" && topic != "bookbook.update")
                return true;

            if ((connection.Topics.Contains("bookbook.update") && topic == "book")
                || (connection.Topics.Contains("book") && topic == "bookbook.update"))
            {
                // Keep snapshot and incremental order book subscriptions on separate connections
                return false;
            }

            return true;
        }

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(CryptoComExchange._serializerContext));

        /// <inheritdoc />
        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new CryptoComSocketMessageHandler();

        /// <inheritdoc />
        protected override CryptoComAuthenticationProvider CreateAuthenticationProvider(CryptoComCredentials credentials)
            => new CryptoComAuthenticationProvider(credentials);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookSnapshotUpdatesAsync(
            string symbol, 
            int depth, 
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage,
            int? updateFrequency = null,
            CancellationToken ct = default)
            => SubscribeToOrderBookSnapshotUpdatesAsync([symbol], depth, onMessage, updateFrequency, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookSnapshotUpdatesAsync(
            IEnumerable<string> symbols,
            int depth,
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage, 
            int? updateFrequency = null,
            CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComOrderBookUpdateInt[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.UpdateTime!.Value);

                onMessage(
                    new DataEvent<CryptoComOrderBookUpdate>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Snapshot)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.UpdateTime, GetTimeOffset())
                        .WithSequenceNumber(item.SequenceNumber)
                    );
            });

            var topics = symbols.Select(x => $"{x}.{depth}").ToArray();
            var subscription = new CryptoComSubscription<CryptoComOrderBookUpdateInt[]>(_logger, this, "book", null, topics, symbols?.ToArray(), handler, false
                , new Dictionary<string, object> {
                    { "book_update_frequency", updateFrequency ?? 100 },
                });
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            string symbol,
            int depth,
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage,
            int? updateFrequency = null,
            CancellationToken ct = default)
            => SubscribeToOrderBookUpdatesAsync([symbol], depth, onMessage, updateFrequency, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            IEnumerable<string> symbols, 
            int depth, 
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage, 
            int? updateFrequency = null,
            CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComOrderBookUpdateInt[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                var timestamp = item.UpdateTime ?? item.Update!.UpdateTime;
                UpdateTimeOffset(timestamp!.Value);

                var seq = item.SequenceNumber != 0 ? item.SequenceNumber : item.Update!.SequenceNumber;
                var prevSeq = item.PreviousSequenceNumber ?? item.Update?.PreviousSequenceNumber;

                var update = item.Update ?? item;
                update.SequenceNumber = seq;
                update.PreviousSequenceNumber = prevSeq;

                onMessage(
                    new DataEvent<CryptoComOrderBookUpdate>(CryptoComExchange.ExchangeName, update, receiveTime, originalData)
                        .WithUpdateType(data.Channel.Equals("book.update", StringComparison.Ordinal) ? SocketUpdateType.Update : SocketUpdateType.Snapshot)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                        .WithSequenceNumber(item.SequenceNumber)
                    );
            });

            var topics = symbols.Select(x => $"{x}.{depth}").ToArray();
            var subscription = new CryptoComSubscription<CryptoComOrderBookUpdateInt[]>(_logger, this, "book", "book.update", topics, symbols?.ToArray(), handler,
                false, new Dictionary<string, object> {
                    { "book_subscription_type", "SNAPSHOT_AND_UPDATE" },
                    { "book_update_frequency", updateFrequency ?? 100 },
                });
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<CryptoComTicker>> onMessage, CancellationToken ct = default)
            => SubscribeToTickerUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComTicker>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComTicker[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComTicker>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComTicker[]>(_logger, this, "ticker", null, symbols.ToArray(), symbols?.ToArray(), handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<CryptoComTrade[]>> onMessage, CancellationToken ct = default)
            => SubscribeToTradeUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComTrade[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComTrade[]>>((receiveTime, originalData, invocations, data) =>
            {
                var timestamp = data.Data.Max(x => x.Timestamp);
                if (invocations != 0)
                    UpdateTimeOffset(timestamp);

                onMessage(
                    new DataEvent<CryptoComTrade[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(invocations == 0 ? SocketUpdateType.Snapshot : SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComTrade[]>(_logger, this, "trade", null, symbols.ToArray(), symbols?.ToArray(), handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<CryptoComKline[]>> onMessage, CancellationToken ct = default)
            => SubscribeToKlineUpdatesAsync([symbol], interval, onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<CryptoComKline[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComKline[]>>((receiveTime, originalData, invocations, data) =>
            {
                onMessage(
                    new DataEvent<CryptoComKline[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComKline[]>(_logger, this, $"candlestick", null, symbols.Select(x => $"{EnumConverter.GetString(interval)}.{x}").ToArray(), symbols?.ToArray(), handler,
                false, new Dictionary<string, object> { { "book_subscription_type", "SNAPSHOT_AND_UPDATE" } });
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
            => SubscribeToIndexPriceUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComValuation[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComValuation>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComValuation[]>(_logger, this, "index", null, symbols.ToArray(), symbols?.ToArray(), handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
            => SubscribeToMarkPriceUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComValuation[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComValuation>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComValuation[]>(_logger, this, "mark", null, symbols.ToArray(), symbols?.ToArray(), handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToSettlementUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
            => SubscribeToSettlementUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToSettlementUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComValuation[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComValuation>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComValuation[]>(_logger, this, "settlement", null, symbols.ToArray(), symbols?.ToArray(), handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToSettlementUpdatesAsync(Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComValuation[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComValuation>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComValuation[]>(_logger, this, "settlement", null, null, null, handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingRateUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
            => SubscribeToFundingRateUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingRateUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComValuation[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComValuation>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComValuation[]>(_logger, this, "funding", null, symbols.ToArray(), symbols?.ToArray(), handler, false);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToEstimatedFundingRateUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
            => SubscribeToEstimatedFundingRateUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToEstimatedFundingRateUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComValuation[]>>((receiveTime, originalData, invocations, data) =>
            {
                var item = data.Data.First();
                UpdateTimeOffset(item.Timestamp);

                onMessage(
                    new DataEvent<CryptoComValuation>(CryptoComExchange.ExchangeName, item, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(item.Timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComValuation[]>(_logger, this, "estimatedfunding", null, symbols.ToArray(), symbols?.ToArray(), handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/market"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(string symbol, Action<DataEvent<CryptoComOrder[]>> onMessage, CancellationToken ct = default)
            => SubscribeToOrderUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComOrder[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComOrder[]>>((receiveTime, originalData, invocations, data) =>
            {
                DateTime? timestamp = data.Data.Any() ? data.Data.Max(x => x.UpdateTime) : null;
                if (invocations != 1 && timestamp != null)
                    UpdateTimeOffset(timestamp.Value);

                onMessage(
                    new DataEvent<CryptoComOrder[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(invocations == 1 ? SocketUpdateType.Snapshot : SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComOrder[]>(_logger, this, "user.order", null, symbols.ToArray(), symbols?.ToArray(), handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(Action<DataEvent<CryptoComOrder[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComOrder[]>>((receiveTime, originalData, invocations, data) =>
            {
                DateTime? timestamp = data.Data.Any() ? data.Data.Max(x => x.UpdateTime) : null;
                if (invocations != 1 && timestamp != null)
                    UpdateTimeOffset(timestamp.Value);

                onMessage(
                    new DataEvent<CryptoComOrder[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(invocations == 1 ? SocketUpdateType.Snapshot : SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                    );
            });

            var topics = new[] { "user.order" };
            var subscription = new CryptoComSubscription<CryptoComOrder[]>(_logger, this, "user.order", null, null, null, handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(string symbol, Action<DataEvent<CryptoComUserTrade[]>> onMessage, CancellationToken ct = default)
            => SubscribeToUserTradeUpdatesAsync([symbol], onMessage, ct);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComUserTrade[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComUserTrade[]>>((receiveTime, originalData, invocations, data) =>
            {
                DateTime? timestamp = data.Data.Any() ? data.Data.Max(x => x.CreateTime) : null;
                if (timestamp != null)
                    UpdateTimeOffset(timestamp.Value);

                onMessage(
                    new DataEvent<CryptoComUserTrade[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComUserTrade[]>(_logger, this, "user.trade", null, symbols.ToArray(), symbols?.ToArray(), handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(Action<DataEvent<CryptoComUserTrade[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComUserTrade[]>>((receiveTime, originalData, invocations, data) =>
            {
                DateTime? timestamp = data.Data.Any() ? data.Data.Max(x => x.CreateTime) : null;
                if (timestamp != null)
                    UpdateTimeOffset(timestamp.Value);

                onMessage(
                    new DataEvent<CryptoComUserTrade[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComUserTrade[]>(_logger, this, "user.trade", null, null, null, handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(Action<DataEvent<CryptoComBalances>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComBalances[]>>((receiveTime, originalData, invocations, data) =>
            {
                onMessage(
                    new DataEvent<CryptoComBalances>(CryptoComExchange.ExchangeName, data.Data.First(), receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComBalances[]>(_logger, this, "user.balance", null, null, null, handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(Action<DataEvent<CryptoComPosition[]>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComPosition[]>>((receiveTime, originalData, invocations, data) =>
            {
                DateTime? timestamp = data.Data.Any() ? data.Data.Max(x => x.UpdateTime) : null;
                if (invocations != 1 && timestamp != null)
                    UpdateTimeOffset(timestamp.Value);

                onMessage(
                    new DataEvent<CryptoComPosition[]>(CryptoComExchange.ExchangeName, data.Data, receiveTime, originalData)
                        .WithUpdateType(invocations == 1 ? SocketUpdateType.Snapshot : SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                        .WithDataTimestamp(timestamp, GetTimeOffset())
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComPosition[]>(_logger, this, "user.positions", null, null, null, handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionBalanceUpdatesAsync(Action<DataEvent<CryptoComBalancePositionUpdate>> onMessage, CancellationToken ct = default)
        {
            var handler = new Action<DateTime, string?, int, CryptoComSubscriptionEvent<CryptoComBalancePositionUpdate[]>>((receiveTime, originalData, invocations, data) =>
            {
                onMessage(
                    new DataEvent<CryptoComBalancePositionUpdate>(CryptoComExchange.ExchangeName, data.Data.First(), receiveTime, originalData)
                        .WithUpdateType(SocketUpdateType.Update)
                        .WithStreamId(data.Subscription)
                        .WithSymbol(data.Symbol)
                    );
            });

            var subscription = new CryptoComSubscription<CryptoComBalancePositionUpdate[]>(_logger, this, "user.position_balance", null, null, null, handler, true);
            return await SubscribeAsync(BaseAddress.AppendPath("exchange/v1/user"), subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #region Queries

        /// <inheritdoc />
        public async Task<QueryResult<CryptoComBalances[]>> GetBalancesAsync(CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/user-balance"
            };

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComBalancesWrapper>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComBalances[]>(result);
            return QueryResult.Ok(result, result.Data.Result.Data);
        }

        /// <inheritdoc />
        public async Task<QueryResult<CryptoComPosition[]>> GetPositionsAsync(string? symbol = null, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/get-positions",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };
            request.Parameters.Add("instrument_name", symbol);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComPositionWrapper>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComPosition[]>(result);
            return QueryResult.Ok(result, result.Data.Result.Data);
        }

        /// <inheritdoc />
        public async Task<QueryResult<CryptoComOrderId>> PlaceOrderAsync(
            string symbol,
            OrderSide side,
            OrderType type,
            decimal? quantity = null, 
            decimal? quoteQuantity = null, 
            decimal? price = null, 
            string? clientOrderId = null,
            bool? postOnly = null,
            TimeInForce? timeInForce = null,
            decimal? triggerPrice = null,
            PriceType? triggerPriceType = null, 
            bool? margin = null, 
            SelfTradePreventionScope? selfTradePreventionScope = null, 
            SelfTradePreventionMode? selfTradePreventionMode = null,
            string? selfTradePreventionId = null,
            bool? isolatedMargin = null,
            string? isolationId = null,
            int? leverage = null,
            decimal? isolatedMarginQuantity = null,
            CancellationToken ct = default)
        {
            var execInsts = new List<string>();
            if (postOnly == true) execInsts.Add("POST_ONLY");
            if (isolatedMargin == true) execInsts.Add("ISOLATED_MARGIN");

            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/create-order",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            request.Parameters.Add("instrument_name", symbol);
            request.Parameters.Add("side", side);
            request.Parameters.Add("type", type);
            request.Parameters.Add("quantity", quantity);
            request.Parameters.Add("notional", quoteQuantity);
            request.Parameters.Add("price", price);
            request.Parameters.Add("client_oid", clientOrderId ?? ExchangeHelpers.RandomString(32));
            request.Parameters.Add("exec_inst", execInsts.ToArray());
            request.Parameters.Add("time_in_force", timeInForce);
            request.Parameters.Add("ref_price", triggerPrice);
            request.Parameters.Add("ref_price_type", triggerPriceType);
            request.Parameters.Add("spot_margin", margin == true ? "MARGIN" : null);
            request.Parameters.Add("stp_scope", selfTradePreventionScope);
            request.Parameters.Add("stp_inst", selfTradePreventionMode);
            request.Parameters.Add("stp_id", selfTradePreventionId);
            request.Parameters.Add("isolation_id", isolationId);
            request.Parameters.Add("leverage", leverage);
            request.Parameters.Add("isolated_margin_amount", isolatedMarginQuantity);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComOrderId>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComOrderId>(result);

            return QueryResult.Ok(result, result.Data.Result);
        }

        /// <inheritdoc />
        public async Task<QueryResult<CryptoComOrderId>> CancelOrderAsync(string? orderId = null, string? clientOrderId = null, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/cancel-order",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };
            request.Parameters.Add("order_id", orderId);
            request.Parameters.Add("client_oid", clientOrderId);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComOrderId>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComOrderId>(result);

            return QueryResult.Ok(result, result.Data.Result);
        }

        /// <inheritdoc />
        public async Task<QueryResult> CancelAllOrdersAsync(string? symbol = null, OrderTypeFilter? type = null, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/cancel-all-orders",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };
            request.Parameters.Add("instrument_name", symbol);
            request.Parameters.Add("type", type);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<object>(this, request, true, 1), ct).ConfigureAwait(false);
            return result;
        }

        /// <inheritdoc />
        public async Task<QueryResult<CryptoComOrderId>> ClosePositionAsync(string symbol, OrderType orderType, decimal? price = null, string? isolationId = null, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/close-position",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };
            request.Parameters.Add("instrument_name", symbol);
            request.Parameters.Add("type", orderType);
            request.Parameters.Add("price", price);
            request.Parameters.Add("isolation_id", isolationId);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComOrderId>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComOrderId>(result);

            return QueryResult.Ok(result, result.Data.Result);
        }


        public async Task<QueryResult<CryptoComOrder[]>> GetOpenOrdersAsync(string? symbol = null, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/get-open-orders",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            request.Parameters.Add("instrument_name", symbol);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComOrderWrapper>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComOrder[]>(result);

            return QueryResult.Ok(result, result.Data.Result.Data);
        }

        public async Task<QueryResult<CallResult<CryptoComListOrderResult>[]>> PlaceMultipleOrdersAsync(IEnumerable<CryptoComOrderRequest> orders, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/create-order-list",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            foreach (var order in orders)
                order.ClientOrderId ??= ExchangeHelpers.RandomString(32);

            request.Parameters.Add("contingency_type", "LIST");
            request.Parameters.Add("order_list", orders.ToArray());

            var resultData = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComOrderQuery(this, request, orders.Count()), ct).ConfigureAwait(false);
            if (!resultData.Success)
                return QueryResult.Fail<CallResult<CryptoComListOrderResult>[]>(resultData);

            var result = new List<CallResult<CryptoComListOrderResult>>();
            foreach (var item in resultData.Data)
            {
                if (item.ErrorCode != null)
                    result.Add(CallResult.Fail<CryptoComListOrderResult>(new ServerError(item.ErrorCode.Value, GetErrorInfo(item.ErrorCode.Value, item.ErrorMessage!))));
                else
                    result.Add(CallResult.Ok(item));
            }

            if (result.All(x => !x.Success))
                return QueryResult.Fail<CallResult<CryptoComListOrderResult>[]>(resultData, new ServerError(new ErrorInfo(ErrorType.AllOrdersFailed, "All orders failed")), result.ToArray());

            return QueryResult.Ok(resultData, result.ToArray());
        }

        public async Task<QueryResult<CryptoComListOrderResult[]>> CancelOrdersAsync(IEnumerable<CryptoComCancelOrderRequest> orders, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/cancel-order-list",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            request.Parameters.Add("contingency_type", "LIST");
            request.Parameters.Add("order_list", orders.ToArray());

            return await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComOrderQuery(this, request, orders.Count()), ct).ConfigureAwait(false);
        }

        public async Task<QueryResult<CryptoComOcoResult>> PlaceOcoOrderAsync(CryptoComOrderRequest order1, CryptoComOrderRequest order2, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/create-order-list",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            order1.ClientOrderId ??= ExchangeHelpers.RandomString(32);
            order2.ClientOrderId ??= ExchangeHelpers.RandomString(32);

            request.Parameters.Add("contingency_type", "OCO");
            request.Parameters.Add("order_list", new[] { order1, order2 });

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComOcoResult>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComOcoResult>(result);

            return QueryResult.Ok(result, result.Data.Result);
        }

        public async Task<QueryResult> CancelOcoOrderAsync(string symbol, string listId, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/cancel-order-list",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            request.Parameters.Add("contingency_type", "OCO");
            request.Parameters.Add("list_id", listId);
            request.Parameters.Add("instrument_name", symbol);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<object>(this, request, true, 1), ct).ConfigureAwait(false);
            return result;
        }

        public async Task<QueryResult<CryptoComWithdrawalResult>> WithdrawAsync(string asset, decimal quantity, string address, string? addressTag = null, string? network = null, string? clientWithdrawId = null, CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/create-withdrawal",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
            };

            request.Parameters.Add("currency", asset);
            request.Parameters.Add("amount", quantity);
            request.Parameters.Add("address", address);
            request.Parameters.Add("address_tag", addressTag);
            request.Parameters.Add("network_id", network);
            request.Parameters.Add("client_wid", clientWithdrawId);

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<CryptoComWithdrawalResult>(this, request, true, 1), ct).ConfigureAwait(false);
            if (!result.Success)
                return QueryResult.Fail<CryptoComWithdrawalResult>(result);

            return QueryResult.Ok(result, result.Data.Result);
        }

        public async Task<QueryResult> SetCancelOnDisconnectAsync(CancellationToken ct = default)
        {
            var request = new CryptoComRequest
            {
                Id = ExchangeHelpers.NextId(),
                Method = "private/set-cancel-on-disconnect",
                Parameters = new Parameters(CryptoComExchange._parameterSerializationSettings)
                {
                    { "scope", "CONNECTION" }
                }
            };

            var result = await QueryAsync(BaseAddress.AppendPath("exchange/v1/user"), new CryptoComQuery<object>(this, request, true, 1), ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        /// <inheritdoc />
        public ICryptoComSocketClientExchangeApiShared SharedClient => _sharedApi.Value;
        /// <inheritdoc />
        public ICryptoComSocketClientExchangeSharedApi SharedApi => _sharedApi.Value;

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverTime = null)
                => CryptoComExchange.FormatSymbol(baseAsset, quoteAsset, tradingMode, deliverTime);
    }
}
