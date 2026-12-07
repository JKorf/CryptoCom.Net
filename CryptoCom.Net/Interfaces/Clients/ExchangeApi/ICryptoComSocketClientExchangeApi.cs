using CryptoCom.Net.Clients.ExchangeApi;
using CryptoCom.Net.Enums;
using CryptoCom.Net.Objects;
using CryptoCom.Net.Objects.Models;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CryptoCom.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// CryptoCom Exchange streams
    /// </summary>
    public interface ICryptoComSocketClientExchangeApi : ISocketApiClient<CryptoComCredentials>, IDisposable
    {
        /// <summary>
        /// Subscribe to order book snapshot updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-book-instrument-name-depth" /><br />
        /// Endpoint:<br />
        /// book.{instrument_name}.{depth}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="depth">The book depth, either 10 or 50</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="updateFrequency">The update frequency, 10, 100 or 500 ms</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookSnapshotUpdatesAsync(
            string symbol,
            int depth,
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage,
            int? updateFrequency = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order book snapshot updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-book-instrument-name-depth" /><br />
        /// Endpoint:<br />
        /// book.{instrument_name}.{depth}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="depth">The book depth, either 10 or 50</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="updateFrequency">The update frequency, 10, 100 or 500 ms</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookSnapshotUpdatesAsync(
            IEnumerable<string> symbols,
            int depth,
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage,
            int? updateFrequency = null, 
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to orderbook delta updates. Initially the orderbook snapshot is pushed, after which only changes are pushed.
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-book-instrument-name-depth" /><br />
        /// Endpoint:<br />
        /// book.update.{instrument_name}.{depth}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="depth">The book depth, either 10 or 50</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="updateFrequency">The update frequency, 10, 100 or 500 ms</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            string symbol,
            int depth,
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage,
            int? updateFrequency = null, 
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to orderbook delta updates. Initially the orderbook snapshot is pushed, after which only changes are pushed.
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-book-instrument-name-depth" /><br />
        /// Endpoint:<br />
        /// book.update.{instrument_name}.{depth}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="depth">The book depth, either 10 or 50</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="updateFrequency">The update frequency, 10, 100 or 500 ms</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(
            IEnumerable<string> symbols, 
            int depth, 
            Action<DataEvent<CryptoComOrderBookUpdate>> onMessage,
            int? updateFrequency = null, 
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-candlestick-timeframe-instrument-name" /><br />
        /// Endpoint:<br />
        /// candlestick.{time_frame}.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="interval">The interval of the kline/candles</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, KlineInterval interval, Action<DataEvent<CryptoComKline[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-candlestick-timeframe-instrument-name" /><br />
        /// Endpoint:<br />
        /// candlestick.{time_frame}.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="interval">The interval of the kline/candles</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(IEnumerable<string> symbols, KlineInterval interval, Action<DataEvent<CryptoComKline[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-ticker-instrument-name" /><br />
        /// Endpoint:<br />
        /// ticker.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<CryptoComTicker>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to ticker updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-ticker-instrument-name" /><br />
        /// Endpoint:<br />
        /// ticker.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComTicker>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to public trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-trade-instrument-name" /><br />
        /// Endpoint:<br />
        /// trade.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<CryptoComTrade[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to public trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-trade-instrument-name" /><br />
        /// Endpoint:<br />
        /// trade.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComTrade[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to index price updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-index-instrument-name" /><br />
        /// Endpoint:<br />
        /// index.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to index price updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-index-instrument-name" /><br />
        /// Endpoint:<br />
        /// index.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToIndexPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mark price updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-mark-instrument-name" /><br />
        /// Endpoint:<br />
        /// mark.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to mark price updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-mark-instrument-name" /><br />
        /// Endpoint:<br />
        /// mark.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarkPriceUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to settlement prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-settlement-instrument-name" /><br />
        /// Endpoint:<br />
        /// settlement.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToSettlementUpdatesAsync(Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to settlement prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-settlement-instrument-name" /><br />
        /// Endpoint:<br />
        /// settlement.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToSettlementUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to settlement prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-settlement-instrument-name" /><br />
        /// Endpoint:<br />
        /// settlement.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToSettlementUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to funding rate updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-funding-instrument-name" /><br />
        /// Endpoint:<br />
        /// funding.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingRateUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to funding rate updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-funding-instrument-name" /><br />
        /// Endpoint:<br />
        /// funding.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToFundingRateUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to estimated funding rate updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-estimatedfunding-instrument-name" /><br />
        /// Endpoint:<br />
        /// estimatedfunding.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToEstimatedFundingRateUpdatesAsync(string symbol, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to estimated funding rate updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-estimatedfunding-instrument-name" /><br />
        /// Endpoint:<br />
        /// estimatedfunding.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToEstimatedFundingRateUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComValuation>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user order updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-order" /><br />
        /// Endpoint:<br />
        /// user.order.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(Action<DataEvent<CryptoComOrder[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user order updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-order-instrument-name" /><br />
        /// Endpoint:<br />
        /// user.order.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(string symbol, Action<DataEvent<CryptoComOrder[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user order updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-order-instrument-name" /><br />
        /// Endpoint:<br />
        /// user.order.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComOrder[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-trade" /><br />
        /// Endpoint:<br />
        /// user.trade.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(Action<DataEvent<CryptoComUserTrade[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-trade-instrument-name" /><br />
        /// Endpoint:<br />
        /// user.trade.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(string symbol, Action<DataEvent<CryptoComUserTrade[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user trade updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-trade-instrument-name" /><br />
        /// Endpoint:<br />
        /// user.trade.{instrument_name}
        /// </para>
        /// </summary>
        /// <param name="symbols">The symbols</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserTradeUpdatesAsync(IEnumerable<string> symbols, Action<DataEvent<CryptoComUserTrade[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user balance updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-balance" /><br />
        /// Endpoint:<br />
        /// user.balance
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToBalanceUpdatesAsync(Action<DataEvent<CryptoComBalances>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user position updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-positions" /><br />
        /// Endpoint:<br />
        /// user.positions
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionUpdatesAsync(Action<DataEvent<CryptoComPosition[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user position and balance updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-channel-user-position-balance" /><br />
        /// Endpoint:<br />
        /// user.position_balance
        /// </para>
        /// </summary>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToPositionBalanceUpdatesAsync(Action<DataEvent<CryptoComBalancePositionUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Get user account balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/rest/private-user-balance" /><br />
        /// Endpoint:<br />
        /// private/user-balance
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComBalances[]>> GetBalancesAsync(CancellationToken ct = default);

        /// <summary>
        /// Get positions for the account
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/rest/private-get-positions" /><br />
        /// Endpoint:<br />
        /// private/get-positions
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSD_PERP`</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComPosition[]>> GetPositionsAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Place a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-user-api-private-create-order-dma" /><br />
        /// Endpoint:<br />
        /// private/create-order
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETH_USDT`</param>
        /// <param name="side">Order side</param>
        /// <param name="type">Order type</param>
        /// <param name="quantity">Order quantity</param>
        /// <param name="quoteQuantity">Quantity in quote asset</param>
        /// <param name="price">Limit price</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="postOnly">Post only order</param>
        /// <param name="timeInForce">Time in force</param>
        /// <param name="triggerPrice">Trigger price</param>
        /// <param name="triggerPriceType">Type of trigger price</param>
        /// <param name="margin">True for spot margin order</param>
        /// <param name="selfTradePreventionScope">Scope for self trade prevention</param>
        /// <param name="selfTradePreventionMode">Mode for self trade prevention</param>
        /// <param name="selfTradePreventionId">Id for self trade prevention</param>
        /// <param name="isolatedMargin">Isolated margin or not</param>
        /// <param name="isolationId">If isolationId is not specified then the order will create a new isolated position. If isolationId is specified then the order will be created for the specified existing isolated position</param>
        /// <param name="leverage">The maximum leverage to be used for the isolated position</param>
        /// <param name="isolatedMarginQuantity">Amount needed to transfer to the isolated position - must a be positive number. If it is not given, the transfer amount will be calculated by the leverage of the isolated position</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComOrderId>> PlaceOrderAsync(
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
            CancellationToken ct = default);
        
        /// <summary>
        /// Cancel an order by id
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-user-api-private-cancel-order" /><br />
        /// Endpoint:<br />
        /// private/cancel-order
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComOrderId>> CancelOrderAsync(string? orderId = null, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel all order fitting the parameters
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-user-api-private-cancel-all-orders" /><br />
        /// Endpoint:<br />
        /// private/cancel-all-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">Filter by symbol</param>
        /// <param name="type">Filter by type</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult> CancelAllOrdersAsync(string? symbol = null, OrderTypeFilter? type = null, CancellationToken ct = default);

        /// <summary>
        /// Close an open position
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-user-api-private-close-position" /><br />
        /// Endpoint:<br />
        /// private/close-position
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETHUSD_PERP`</param>
        /// <param name="orderType">Type of order to use</param>
        /// <param name="price">Price for limit order</param>
        /// <param name="isolationId">Isolated position id</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComOrderId>> ClosePositionAsync(string symbol, OrderType orderType, decimal? price = null, string? isolationId = null, CancellationToken ct = default);

        /// <summary>
        /// Get user open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/rest/private-get-open-orders" /><br />
        /// Endpoint:<br />
        /// private/get-open-orders
        /// </para>
        /// </summary>
        /// <param name="symbol">Filter by symbol, for example `ETH_USDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComOrder[]>> GetOpenOrdersAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Place multiple orders in a single call. Note that this call will return success even when all or some of the requests fail. Make sure to check the result data.
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-user-api-private-create-order-list" /><br />
        /// Endpoint:<br />
        /// private/create-order-list
        /// </para>
        /// </summary>
        /// <param name="orders">Orders to place, max 10</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CallResult<CryptoComListOrderResult>[]>> PlaceMultipleOrdersAsync(IEnumerable<CryptoComOrderRequest> orders, CancellationToken ct = default);

        /// <summary>
        /// Cancel multiple orders in a single call. Note that this call will return success even when all or some of the requests fail. Make sure to check the result data.
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-user-api-private-cancel-order-list" /><br />
        /// Endpoint:<br />
        /// private/cancel-order-list
        /// </para>
        /// </summary>
        /// <param name="orders">Orders to cancel</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComListOrderResult[]>> CancelOrdersAsync(IEnumerable<CryptoComCancelOrderRequest> orders, CancellationToken ct = default);

        /// <summary>
        /// Place a new OCO (One Cancels Other) order
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-docs.crypto.com/exchange/v1/rest-ws/index.html#private-create-order-list-oco" /><br />
        /// Endpoint:<br />
        /// private/create-order-list
        /// </para>
        /// </summary>
        /// <param name="order1">First order</param>
        /// <param name="order2">Second order</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComOcoResult>> PlaceOcoOrderAsync(CryptoComOrderRequest order1, CryptoComOrderRequest order2, CancellationToken ct = default);

        /// <summary>
        /// Cancel an OCO order
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-docs.crypto.com/exchange/v1/rest-ws/index.html#private-cancel-order-list-oco" /><br />
        /// Endpoint:<br />
        /// private/cancel-order-list
        /// </para>
        /// </summary>
        /// <param name="symbol">Symbol</param>
        /// <param name="listId">List id to cancel</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<QueryResult> CancelOcoOrderAsync(string symbol, string listId, CancellationToken ct = default);
        
        /// <summary>
        /// Withdraw funds
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/rest/private-create-withdrawal" /><br />
        /// Endpoint:<br />
        /// private/create-withdrawal
        /// </para>
        /// </summary>
        /// <param name="asset">Asset to withdraw</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="address">Target address</param>
        /// <param name="addressTag">Address tag</param>
        /// <param name="network">Network to use</param>
        /// <param name="clientWithdrawId">Client id</param>
        /// <param name="ct">Cancellation token</param>
        Task<QueryResult<CryptoComWithdrawalResult>> WithdrawAsync(string asset, decimal quantity, string address, string? addressTag = null, string? network = null, string? clientWithdrawId = null, CancellationToken ct = default);

        /// <summary>
        /// Set all open orders created by this connection to cancel when the connection is interrupted. There is no way to cancel this once set, unsubscribing is considered a loss of connection.
        /// <para>
        /// Docs:<br />
        /// <a href="https://exchange-developer.crypto.com/exchange/v1/docs/api/websocket/ws-client-commands-set-cancel-on-disconnect-request" /><br />
        /// Endpoint:<br />
        /// private/set-cancel-on-disconnect
        /// </para>
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<QueryResult> SetCancelOnDisconnectAsync(CancellationToken ct = default);

        /// <summary>
        /// [V1] Get the shared socket requests client. For new implementations prefer <see cref="SharedApi"/>
        /// </summary>
        public ICryptoComSocketClientExchangeApiShared SharedClient { get; }
        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public ICryptoComSocketClientExchangeSharedApi SharedApi { get; }
    }
}
