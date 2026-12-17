# ![CryptoCom.Net](https://raw.githubusercontent.com/JKorf/CryptoCom.Net/main/CryptoCom.Net/Icon/icon.png) CryptoCom.Net  

[![.NET](https://img.shields.io/github/actions/workflow/status/JKorf/CryptoCom.Net/dotnet.yml?style=for-the-badge)](https://github.com/JKorf/CryptoCom.Net/actions/workflows/dotnet.yml) ![License](https://img.shields.io/github/license/JKorf/CryptoCom.Net?style=for-the-badge)
![Since](https://img.shields.io/badge/since-2024-brightgreen?style=for-the-badge)

[![Docs](https://img.shields.io/badge/Docs-CryptoCom.Net-1b7f50?style=for-the-badge)](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=CryptoCom.Net)

CryptoCom.Net is a client library for accessing the [Crypto.com REST and Websocket API](https://exchange-docs.crypto.com/exchange/v1/rest-ws/index.html#introduction). 

## Features
* Response data is mapped to descriptive models
* Input parameters and response values are mapped to discriptive enum values where possible
* High performance
* Automatic websocket (re)connection management 
* Client side rate limiting 
* Client side order book implementation
* Support for managing different accounts
* Extensive logging
* Support for different environments
* Easy integration with other exchange client based on the CryptoExchange.Net base library
* Native AOT support

## Documentation

The [CryptoCom.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=CryptoCom.Net) is the main resource for installing, configuring, and using the library.

| Resource | Description |
|--|--|
| [Client guide](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=CryptoCom.Net) | Installation, REST and WebSocket clients, authentication, dependency injection, error handling, and advanced features |
| [Examples](https://cryptoexchange.jkorf.dev/docs/exchange-clients/examples?library=CryptoCom.Net) | Common REST and WebSocket operations |
| [API reference](https://cryptoexchange.jkorf.dev/docs/exchange-clients/reference?library=CryptoCom.Net) | Client interfaces, methods, and properties |
| [Shared API guide](https://cryptoexchange.jkorf.dev/docs/shared-api) | Common interfaces and models for working with multiple exchanges |

## Supported Frameworks
The library is targeting both `.NET Standard 2.0` and `.NET Standard 2.1` for optimal compatibility, as well as the latest dotnet versions to use the latest framework features.

|.NET implementation|Version Support|
|--|--|
|.NET Core|`2.0` and higher|
|.NET Framework|`4.6.1` and higher|
|Mono|`5.4` and higher|
|Xamarin.iOS|`10.14` and higher|
|Xamarin.Android|`8.0` and higher|
|UWP|`10.0.16299` and higher|
|Unity|`2018.1` and higher|

## Install the library

### NuGet 
[![NuGet version](https://img.shields.io/nuget/v/CryptoCom.net.svg?style=for-the-badge)](https://www.nuget.org/packages/CryptoCom.Net)  [![Nuget downloads](https://img.shields.io/nuget/dt/CryptoCom.Net.svg?style=for-the-badge)](https://www.nuget.org/packages/CryptoCom.Net)

	dotnet add package CryptoCom.Net
	
### GitHub packages
CryptoCom.Net is available on [GitHub packages](https://github.com/JKorf/CryptoCom.Net/pkgs/nuget/CryptoCom.Net). You'll need to add `https://nuget.pkg.github.com/JKorf/index.json` as a NuGet package source.

### Download release
[![GitHub Release](https://img.shields.io/github/v/release/JKorf/CryptoCom.Net?style=for-the-badge&label=GitHub)](https://github.com/JKorf/CryptoCom.Net/releases)

The NuGet package files are added along side the source with the latest GitHub release which can found [here](https://github.com/JKorf/CryptoCom.Net/releases).

## How to use
*Basic request:*
```csharp
// Get the ETH/USD ticker via rest request
var restClient = new CryptoComRestClient();
var tickerResult = await restClient.ExchangeApi.ExchangeData.GetTickerAsync("ETH_USD");
var lastPrice = tickerResult.Data.LastPrice;
```
	
*Place order:*
```csharp
var restClient = new CryptoComRestClient(opts => {
	opts.ApiCredentials = new CryptoComCredentials("APIKEY", "APISECRET");
});

// Place Limit order to buy 0.1 ETH at 2000
var orderResult = await restClient.ExchangeApi.Trading.PlaceOrderAsync(
    "ETH_USDT",
    OrderSide.Buy,
    OrderType.Limit,
    0.1m,
    price: 2000);
```

*WebSocket subscription:*
```csharp
// Subscribe to ETH/USD ticker updates via the websocket API
var socketClient = new CryptoComSocketClient();
var tickerSubscriptionResult = socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync("ETH_USD", (update) => 
{
  var lastPrice = update.Data.LastPrice;
});
```

For more examples and explanations, continue with the [CryptoCom.Net documentation](https://cryptoexchange.jkorf.dev/docs/exchange-clients?library=CryptoCom.Net) or browse the [compilable repository examples](https://github.com/JKorf/CryptoCom.Net/tree/main/Examples).

## AI documentation

- [Library skill](.claude/skills/cryptocom-net/SKILL.md): Consumer guidance and API references.
- [Repository instructions](AGENTS.md): Development workflow and documentation ownership.
- [llms.txt](llms.txt): Local documentation index.
- [Complete examples](Examples/ai-friendly/): Programs compiled by the documentation test.

## Shared / unified API

The CryptoExchange.Net [Shared API V2](https://cryptoexchange.jkorf.dev/docs/shared-api) provides exchange-agnostic interfaces and models for common operations such as retrieving tickers, order books and balances, placing orders, and subscribing to market updates.

V2 uses a strict interface per capability. The `SharedApi` property on each API surface therefore exposes only the operations or subscriptions that surface actually supports. `ICryptoComSharedApiClient` groups the exchange's Shared API surfaces for dependency injection and runtime capability lookup.

### Access a strict capability

```csharp
using CryptoCom.Net.Clients;
using CryptoExchange.Net.SharedApis;

using var restClient = new CryptoComRestClient();
IGetTickerRest tickerClient = restClient.ExchangeApi.SharedApi;

var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
var result = await tickerClient.GetTickerAsync(
    new GetTickerRequest(symbol));

if (!result.Success)
{
    Console.WriteLine(result.Error);
    return;
}

Console.WriteLine(result.Data.LastPrice);
```

The request and response models belong to `CryptoExchange.Net.SharedApis`, so the same operation can accept another exchange's `IGetTickerRest` implementation. When using dependency injection, inject `ICryptoComSharedApiClient` to access all of the exchange's Shared API surfaces or inject a capability such as `IGetTickerRest` directly. Use `GetCapability` on the aggregate when the operation, transport, or trading mode is selected at runtime.

## CryptoExchange.Net
CryptoCom.Net is based on the [CryptoExchange.Net](https://github.com/JKorf/CryptoExchange.Net) base library. Other exchange API implementations based on the CryptoExchange.Net base library are available and follow the same logic.

CryptoExchange.Net also provides [shared access to different exchange APIs](https://cryptoexchange.jkorf.dev/docs/shared-api).

|Exchange|Repository|Nuget|
|--|--|--|
|Aster|[JKorf/Aster.Net](https://github.com/JKorf/Aster.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Aster.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Aster.Net)|
|Binance|[JKorf/Binance.Net](https://github.com/JKorf/Binance.Net)|[![Nuget version](https://img.shields.io/nuget/v/Binance.net.svg?style=flat-square)](https://www.nuget.org/packages/Binance.Net)|
|BingX|[JKorf/BingX.Net](https://github.com/JKorf/BingX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.BingX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.BingX.Net)|
|Bitfinex|[JKorf/Bitfinex.Net](https://github.com/JKorf/Bitfinex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitfinex.net.svg?style=flat-square)](https://www.nuget.org/packages/Bitfinex.Net)|
|Bitget|[JKorf/Bitget.Net](https://github.com/JKorf/Bitget.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Bitget.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Bitget.Net)|
|Bitstamp|[JKorf/Bitstamp.Net](https://github.com/JKorf/Bitstamp.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitstamp.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitstamp.Net)|
|Bitunix|[JKorf/Bitunix.Net](https://github.com/JKorf/Bitunix.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bitunix.Net.svg?style=flat-square)](https://www.nuget.org/packages/Bitunix.Net)|
|Bitvavo|[JKorf/Bitvavo.Net](https://github.com/JKorf/Bitvavo.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Bitvavo.Net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Bitvavo.Net)|
|BloFin|[JKorf/BloFin.Net](https://github.com/JKorf/BloFin.Net)|[![Nuget version](https://img.shields.io/nuget/v/BloFin.net.svg?style=flat-square)](https://www.nuget.org/packages/BloFin.Net)|
|Bybit|[JKorf/Bybit.Net](https://github.com/JKorf/Bybit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Bybit.net.svg?style=flat-square)](https://www.nuget.org/packages/Bybit.Net)|
|Coinbase|[JKorf/Coinbase.Net](https://github.com/JKorf/Coinbase.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Coinbase.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Coinbase.Net)|
|CoinGecko|[JKorf/CoinGecko.Net](https://github.com/JKorf/CoinGecko.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinGecko.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinGecko.Net)|
|CoinW|[JKorf/CoinW.Net](https://github.com/JKorf/CoinW.Net)|[![Nuget version](https://img.shields.io/nuget/v/CoinW.net.svg?style=flat-square)](https://www.nuget.org/packages/CoinW.Net)|
|DeepCoin|[JKorf/DeepCoin.Net](https://github.com/JKorf/DeepCoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/DeepCoin.net.svg?style=flat-square)](https://www.nuget.org/packages/DeepCoin.Net)|
|Gate.io|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![Nuget version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|
|HTX|[JKorf/HTX.Net](https://github.com/JKorf/HTX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.HTX.net.svg?style=flat-square)](https://www.nuget.org/packages/Jkorf.HTX.Net)|
|HyperLiquid|[JKorf/HyperLiquid.Net](https://github.com/JKorf/HyperLiquid.Net)|[![Nuget version](https://img.shields.io/nuget/v/HyperLiquid.Net.svg?style=flat-square)](https://www.nuget.org/packages/HyperLiquid.Net)|
|Gate.io|[JKorf/GateIo.Net](https://github.com/JKorf/GateIo.Net)|[![Nuget version](https://img.shields.io/nuget/v/GateIo.net.svg?style=flat-square)](https://www.nuget.org/packages/GateIo.Net)|
|Kraken|[JKorf/Kraken.Net](https://github.com/JKorf/Kraken.Net)|[![Nuget version](https://img.shields.io/nuget/v/KrakenExchange.net.svg?style=flat-square)](https://www.nuget.org/packages/KrakenExchange.Net)|
|Kucoin|[JKorf/Kucoin.Net](https://github.com/JKorf/Kucoin.Net)|[![Nuget version](https://img.shields.io/nuget/v/Kucoin.net.svg?style=flat-square)](https://www.nuget.org/packages/Kucoin.Net)|
|LBank|[JKorf/LBank.Net](https://github.com/JKorf/LBank.Net)|[![Nuget version](https://img.shields.io/nuget/v/LBank.net.svg?style=flat-square)](https://www.nuget.org/packages/LBank.Net)|
|Lighter|[JKorf/Lighter.Net](https://github.com/JKorf/Lighter.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Lighter.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Lighter.Net)|
|Mexc|[JKorf/Mexc.Net](https://github.com/JKorf/Mexc.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.Mexc.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.Mexc.Net)|
|OKX|[JKorf/OKX.Net](https://github.com/JKorf/OKX.Net)|[![Nuget version](https://img.shields.io/nuget/v/JK.OKX.net.svg?style=flat-square)](https://www.nuget.org/packages/JK.OKX.Net)|
|Pionex|[JKorf/Pionex.Net](https://github.com/JKorf/Pionex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Pionex.net.svg?style=flat-square)](https://www.nuget.org/packages/Pionex.Net)|
|Polymarket|[JKorf/Polymarket.Net](https://github.com/JKorf/Polymarket.Net)|[![Nuget version](https://img.shields.io/nuget/v/Polymarket.net.svg?style=flat-square)](https://www.nuget.org/packages/Polymarket.Net)|
|Tapbit|[JKorf/Tapbit.Net](https://github.com/JKorf/Tapbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Tapbit.net.svg?style=flat-square)](https://www.nuget.org/packages/Tapbit.Net)|
|Toobit|[JKorf/Toobit.Net](https://github.com/JKorf/Toobit.Net)|[![Nuget version](https://img.shields.io/nuget/v/Toobit.net.svg?style=flat-square)](https://www.nuget.org/packages/Toobit.Net)|
|Upbit|[JKorf/Upbit.Net](https://github.com/JKorf/Upbit.Net)|[![Nuget version](https://img.shields.io/nuget/v/JKorf.Upbit.net.svg?style=flat-square)](https://www.nuget.org/packages/JKorf.Upbit.Net)|
|Weex|[JKorf/Weex.Net](https://github.com/JKorf/Weex.Net)|[![Nuget version](https://img.shields.io/nuget/v/Weex.net.svg?style=flat-square)](https://www.nuget.org/packages/Weex.Net)|
|WhiteBit|[JKorf/WhiteBit.Net](https://github.com/JKorf/WhiteBit.Net)|[![Nuget version](https://img.shields.io/nuget/v/WhiteBit.net.svg?style=flat-square)](https://www.nuget.org/packages/WhiteBit.Net)|
|XT|[JKorf/XT.Net](https://github.com/JKorf/XT.Net)|[![Nuget version](https://img.shields.io/nuget/v/XT.net.svg?style=flat-square)](https://www.nuget.org/packages/XT.Net)|

When using multiple of these API's the [CryptoClients.Net](https://github.com/JKorf/CryptoClients.Net) package can be used which combines this and the other packages and allows easy access to all exchange API's.

## Discord
[![Nuget version](https://img.shields.io/discord/847020490588422145?style=for-the-badge)](https://discord.gg/MSpeEtSY8t)  
A Discord server is available [here](https://discord.gg/MSpeEtSY8t). For discussion and/or questions around the CryptoExchange.Net and implementation libraries, feel free to join.

## Supported functionality

### Exchange REST API
|API|Supported|Location|
|--|--:|--|
|Reference and Market Data|✓|`restClient.ExchangeApi.ExchangeData`|
|Account Balance and Position|✓|`restClient.ExchangeApi.Account` / `restClient.ExchangeApi.Trading`|
|Trading|✓|`restClient.ExchangeApi.Account` / `restClient.ExchangeApi.Trading`|
|Advanced Order Management|✓|`restClient.ExchangeApi.Trading`|
|Order, Trade, Transaction History|✓|`restClient.ExchangeApi.Account` / `restClient.ExchangeApi.Trading`|
|Wallet|✓|`restClient.ExchangeApi.Account`|
|Staking|✓|`restClient.ExchangeApi.Staking`|

### Exchange Websocket API
|API|Supported|Location|
|--|--:|--|
|User subscription|✓|`socketClient.ExchangeApi`|
|Order management|✓|`socketClient.ExchangeApi`|
|Market subscription|✓|`socketClient.ExchangeApi`|

## Support the project
Any support is greatly appreciated.

### Referal
If you do not yet have an account please consider using this referal link to sign up:  
[Link](https://crypto.com/exch/26ge92xbkn)

### Donate
Make a one time donation in a crypto currency of your choice. If you prefer to donate in a different currency or network send me a message.
   
**USDT (TRX)**  TKigKeJPXZYyMVDgMyXxMf17MWYia92Rjd 

### Sponsor
Alternatively, sponsor me on Github using [Github Sponsors](https://github.com/sponsors/JKorf). 

## Release notes
* Version 4.11.0 - 17 Dec 2026
    * Updated CryptoExchange.Net to v13.9.0
    * Updated Shared API implementations to Lazy to reduce overhead when not used

* Version 4.10.0 - 08 Dec 2026
    * Updated CryptoExchange.Net to v13.6.0
    * Added updateFrequency parameter to SubscribeToOrderBookSnapshotUpdatesAsync and SubscribeToOrderBookUpdatesAsync
    * Added Shared API SubscribeToIncrementalOrderBookUpdatesAsync implementation
    * Added CryptoComClientOrderBookFactory and IClientOrderBookFactory DI service

* Version 4.9.0 - 27 Nov 2026
    * Updated CryptoExchange.Net to v13.4.0
    * Fixed websocket message routing issue when using both snapshot and incremental order book subscription
    * Fixed Shared API GetAssetAsync not marked as authenticated

* Version 4.8.0 - 17 Nov 2026
    * Updated CryptoExchange.Net to v13.3.0

* Version 4.7.0 - 23 Oct 2026
    * Updated CryptoExchange.Net to v13.2.2
    * Updated REST error handling
    * Fixed some rate limiting issue

* Version 4.6.0 - 30 Sep 2026
    * Updated CryptoExchange.Net to V13.1.0

* Version 4.5.0 - 24 Sep 2026
    * Updated CryptoExchange.Net to v13.0.0
    * Shared APIs
      * Added SharedApi V2 support
      * Added `.SharedApi` property to clients
      * Added `(I)CryptoComSharedApiClient` containing all V2 SharedApi references
      * Added `SharedApi` to `CryptoComOptions` to provide SharedApi related options
      * See https://cryptoexchange.jkorf.dev/docs/shared-api?sharedApiVersion=v2 for more info about the V2 update and https://github.com/JKorf/CryptoExchange.Net/blob/master/docs/SHARED_API_V2_MIGRATION.md for migrating from V1
      * SharedApi V1 will still be supported 
    * Rate limiting
      * Added rate limit admission callback to client options to allow rate limit admission ruling on request definition
      * Added `WithRateLimitAdmissionAsync` to client to allow rate limit admission ruling on a specific request
      * Update rate limit safety margin logic
      * Fixed some rate limit calculation issues
    * Request coalescing
      * Sending identical public GET requests on the same client at the same time will only send a single request to the server and use the same response
      * Coalescing is enabled by default and can be disabled with the `RequestCoalescingEnabled` client option
    * Added OnChainWithdrawal value to TransactionType enum

* Version 4.4.0 - 21 Aug 2026
    * Updated to CryptoExchange.Net v12.5.0
    * Added Shared ISpotOrderManagementSocketClient, IFuturesOrderManagementSocketClient implementations

* Version 4.3.0 - 29 Jul 2026
    * Updated CryptoExchange.Net to version 12.4.0
    * Added calculation of AveragePrice on Shared order models if data is available and AveragePrice is not set
    * Added DebuggerDisplay attributes to Result models
    * Added AveragePrice property to SharedQuantity model
    * Updated SharedFuturesTicker, SharedSpotTicker, SharedTrade and SharedKline to use SharedOrderQuantity for volumes/quantities

* Version 4.2.0 - 21 Jul 2026
    * Updated CryptoExchange.Net to v12.2.0 
    * Added SpotSymbolCatalog to Shared ISpotSymbolRestClient interface
    * Added FuturesSymbolCatalog to Shared IFuturesSymbolRestClient interface
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to GetSymbolsRequest model
    * Added DisplayName to SharedSpotSymbol and SharedFuturesSymbol models
    * Added BaseAssetType, BaseAssetSubType, QuoteAssetType and QuoteAssetSubType to SharedSpotSymbol and SharedFuturesSymbol models
    * Added DebuggerDisplay attributes to Shared models
    * Updated ExpiryTime to nullable on CryptoComSymbol

* Version 4.1.0 - 09 Jul 2026
    * Updated CryptoExchange.Net to v12.1.0
    * Added TradeMatchId to CryptoComTrade model, update timestamp to nano seconds accuracy
    * Added BetaProduct, MarginBuyEnabled and MarginSellEnabled properties to CryptoComSymbol model
    * Added mapping OrderSide enum values
    * Added PhoneCountryCode, IncropCountryCode and OnboardEntity to CryptoComAccountDetails model
    * Added HourlyInterestRate, Terminatable, HasRisk, TotalBorrow, TotalRiskExposure to CryptoComBalances model
    * Added TransactionId and SourceAddress to CryptoComDeposit model
    * Updated CryptoComRiskParameters response model
    * Fixed test/trade subscription timestamp deserialization

* Version 4.0.0 - 29 Jun 2026
    * Result types:
      * (Web)CallResult types are replaced by HttpResult, WebSocketResult and QueryResult with the same logic
      * WebSocketResult and QueryResult now return additional info for websocket operations
      * Updated result types to record type
      * Removed implicit result type conversion to bool, `if (result)` no longer works, instead use `if (result.Success)`
      * Fixed result object nullability hinting, for example Data might be null if Success isn't checked for true
    * Clients:
      * Added ToString overrides on base API types
      * Added Exchange property on BaseApiClient
      * Added ApiCredentials property on Api clients
      * Updated ILogger source from client name to topic specific client name
      * Removed logging from client creation
      * Fixed issue in SocketApiClient.GetSocketConnection causing requests to always wait the full max 10 seconds when there was a reconnecting socket
    * Shared APIs:
      * Added missing dedicated option types
      * Added Discover method on ISharedClient interface, returning info on supported capabilities and operations
      * Added ResetStaticExchangeParameters method on ExchangeParameters
      * Added Status property to SharedWithdrawal model
      * Added TradingModes property to SharedBalance model
      * Updated Shared ExchangeParameters parameter names to be case insensitive
      * Updated code comments
      * Replaced ExchangeResult with ExchangeCallResult type
      * Removed TradingMode from the response model, only maintained on models where it makes sense
    * Added async streaming on UserDataTracker items with StreamUpdatesAsync
    * Added cancellation token support to UserDataTracker starting
    * Added SupportedEnvironments property to PlatformInfo
    * Added Clear() method on UserClientProvider to clear all cached clients
    * Added setter to CryptoComExchange.RateLimiter to allow custom rate limit settings
    * Added CryptoComSymbol ContractSize property
    * Various small performance improvements
    * Fixed websocket connection attempts counting towards rate limit even when server could not be reached
