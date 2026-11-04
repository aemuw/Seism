# Джерела й актуальність

Початковий product/technology review — 2026-11-04. Це documentation review, не hands-on comparative benchmark і не систематичний literature review. Зміни продуктів/тарифів перевіряти перед використанням у записці.

## Прямі аналоги

| Джерело | Що підтверджує |
|---|---|
| [Gremlin dependencies](https://www.gremlin.com/docs/reliability-management-dependencies) | Automatic DNS/socket dependency discovery; не можна називати graph/discovery унікальним |
| [Gremlin RM](https://www.gremlin.com/docs/reliability-management-overview) | Service/dependency resilience tests і reliability scoring |
| [Gremlin Foresight](https://www.gremlin.com/docs/foresight-ai-overview) | AI assistance/recommendations/reports уже є у конкурентів |
| [Steadybit discovery](https://docs.steadybit.com/concepts/discovery) | Extension-based automatic target discovery |
| [Steadybit compatibility](https://docs.steadybit.com/quick-start/compatibility) | Standalone container/network actions; K8s не є universal prerequisite конкурентів |
| [Steadybit Landscape](https://docs.steadybit.com/use-steadybit/explorer/landscape) | Explorer/advice/target selection workflow |
| [Chaos Mesh](https://chaos-mesh.org/docs/) | K8s-native faults/workflows/UI |
| [Litmus architecture](https://docs.litmuschaos.io/docs/architecture/overview/) | Control/execution planes і chaos orchestration |
| [Dev Proxy](https://learn.microsoft.com/en-us/microsoft-cloud/dev/dev-proxy/overview) | Local API failures/throttling/latency, polyglot і free/open-source workflow |
| [Dev Proxy guides](https://learn.microsoft.com/en-us/microsoft-cloud/dev/dev-proxy/how-to/overview) | API analysis/local model integration, не приписувати AI explanation унікальності |
| [AWS FIS](https://aws.amazon.com/documentation-overview/fis/) | Managed cloud faults/scenarios/visibility |
| [AWS stop conditions](https://docs.aws.amazon.com/fis/latest/userguide/stop-conditions.html) | Guardrails існують; safety необхідна, але не окрема новизна |
| [Azure Chaos Studio](https://learn.microsoft.com/en-us/azure/chaos-studio/chaos-studio-overview) | Workspaces resource discovery/scenario recommendations; описаний preview status перевірити при цитуванні |
| [Chaos Toolkit discovery](https://chaostoolkit.org/reference/usage/discover/) | Extension capabilities/discovery; не плутати з повним source architecture analysis |
| [Harness architecture](https://github.com/harness/developer-hub/blob/main/docs/resilience-testing/architecture.md) | Discovery/experiment automation overlap |

Повна comparison table/limitations — technical-design §29. «Не підтверджено» не означає «відсутнє».

## Технічні основи

- [Toxiproxy](https://github.com/Shopify/toxiproxy/blob/main/README.md): configured TCP routes, directional toxics; не переписувати готовий backend без причини.
- [OpenTelemetry signals](https://opentelemetry.io/docs/concepts/signals/): OTel не query database і не автоматичний повний graph.
- [OTel service graph connector](https://github.com/open-telemetry/opentelemetry-collector-contrib/blob/main/connector/servicegraphconnector/README.md): aggregate interaction metrics не замінюють trace evidence.
- [PostgreSQL recursive queries](https://www.postgresql.org/docs/current/queries-with.html): graph traversal без окремої graph DB.
- [Roslyn object model](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/compiler-api-model), [Tree-sitter](https://tree-sitter.github.io/tree-sitter/), [TS Compiler API](https://github.com/microsoft/TypeScript/wiki/Using-the-Compiler-API), [JavaParser](https://javaparser.org/getting-started.html): syntax/semantic boundaries; APIs версіонувати.
- [React Flow](https://reactflow.dev/learn), [SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr): reusable UI/live infrastructure.
- [Aspire polyglot](https://aspire.dev/hub/glossary/polyglot/): integration option, не requirement target .NET.

## Setup/GitHub, перевірено під час перенесення

- [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core): .NET 10 LTS, .NET 9 не обирати як нову довготривалу основу.
- [.NET 10 download](https://dotnet.microsoft.com/en-us/download/dotnet/10.0): встановлювати SDK.
- [Node releases](https://nodejs.org/en/about/previous-releases): installed Node 24 належить до LTS line; exact patch оновлюється окремо.
- [VS Code .NET](https://code.visualstudio.com/docs/languages/dotnet): SDK і C# tooling різні компоненти.
- [GitHub local code import](https://docs.github.com/en/migrations/importing-source-code/using-the-command-line-to-import-source-code/adding-locally-hosted-code-to-github): init existing folder, empty remote, review staged content, push.
- [Docker Desktop Windows](https://docs.docker.com/desktop/setup/install/windows-install/): supported install/backend requirements; installed CLI не доводить daemon readiness.

## AI providers

[Gemini pricing](https://ai.google.dev/gemini-api/docs/pricing), [Groq billing](https://console.groq.com/docs/billing-faqs), [Groq limits](https://console.groq.com/docs/rate-limits), [Mistral experimentation](https://mistral.ai/news/mistral-vibe-2-0/). Free-tier availability/quotas/data usage/region/license мінливі; не фіксувати «безкоштовно назавжди». Локальна модель потребує hardware і license check.

## Що ще дослідити

Академічні методи architecture recovery/dependency inference/causal impact/chaos evaluation, actual pilot workflows, supported SDK semantic conventions, native process supervision/OS ownership. Не створювати bibliography з назв статей, які не прочитано. Не стверджувати, що торгову марку Seism перевірено.
