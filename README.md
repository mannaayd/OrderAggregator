# Order Aggregator

Toto je řešení testového zadání pro cbData: webová služba pro příjem objednávek, jejich agregaci podle `productId` a pravidelné odesílání agregovaných dat do interního systému.

## Co bylo použito

- .NET 10 a ASP.NET Core Web API
- vrstvená architektura: API, Application, Domain, Infrastructure, Contracts
- Mediator pro oddělení controlleru od aplikační logiky
- Mapperly pro mapování API kontraktů na aplikační příkazy
- FluentValidation pro validační pipeline
- logging pipeline pro průřezové logování
- ProblemDetails a globální exception handler
- bounded `Channel` pro příjem velkého množství malých objednávek
- background service pro agregaci a pravidelné odesílání dat
- konfigurovatelné `FlushIntervalSeconds` a `QueueCapacity`
- in-memory implementace perzistence agregovaných dat
- Swagger UI pro ruční testování API
- NUnit testy
- samostatný konzolový projekt pro jednoduchý zátěžový test

## Možná zlepšení

1. **Perzistence dat**

   Aktuálně jsou agregovaná data držena v paměti. Pro produkční provoz by bylo vhodné přidat trvalou perzistenci, například Redis. Díky tomu by se objednávky neztratily při restartu aplikace.

2. **Outbox a retry mechanismus**

   Při odesílání do interního systému by bylo vhodné použít outbox pattern. Agregovaná data by se nejdříve uložila jako čekající zpráva a až po úspěšném odeslání by se označila jako odeslaná. Pokud interní systém dočasně neodpovídá, služba může odeslání opakovat.

3. **Autorizace**

   Endpoint pro příjem objednávek by neměl být veřejně dostupný bez kontroly přístupu. Jednoduché řešení může být API key v HTTP headeru. Pro větší systém by bylo vhodné použít JWT tokeny a standardní ASP.NET Core authorization policies.

4. **Inbox a idempotence**

   Pokud by klienti posílali objednávky opakovaně kvůli timeoutu nebo síťové chybě, služba by mohla stejnou zprávu zpracovat vícekrát. Pro produkční provoz by bylo vhodné přidat inbox pattern a idempotency key, aby bylo možné poznat již zpracované požadavky a bezpečně ignorovat duplicity.
