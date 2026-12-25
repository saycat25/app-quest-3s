# Arquitetura técnica

## Plataforma

- Alvo inicial: Meta Quest 3S.
- Runtime: Meta Horizon OS.
- Engine: Unity 6.1 ou posterior.
- Renderização: Universal Render Pipeline 17.1.0.
- XR provider: Unity OpenXR Plugin 1.15.1.
- Meta SDK: Meta XR All-in-One 210.0.
- Input System: 1.14.2.
- XR Plug-in Management: 4.5.0.
- Build: Android ARM64 / IL2CPP.

A Meta recomenda Unity OpenXR para projetos novos e identifica Oculus XR Plugin como depreciado. A documentação Meta atual indica o Meta XR SDK v74 ou posterior com esse provider. O All-in-One 210.0 está declarado no manifesto e instala os pacotes Core, Interaction e outros pacotes Meta como dependências.

## Camadas

### Presentation
Cena imersiva, iluminação, painéis espaciais, textos e feedback visual. O shell é criado proceduralmente por AppBootstrap.

### Interaction
WorldUiRaycaster lê pose e gatilho dos controles XR e executa seleção por Physics.Raycast. O fim do raio acompanha a colisão. WorldButton mantém uma coleção de ponteiros em hover para que os dois controles possam apontar simultaneamente sem apagar o destaque um do outro. Um pulso háptico breve é enviado somente quando o dispositivo informa suporte a impulso e a preferência de háptica está ativada; a pessoa pode desativá-la nas configurações. O botão secundário dos controles executa voltar.

### Application Core
AppBootstrap coordena ciclo de vida, navegação, tema e criação da interface. AppModuleCatalog mantém a lista de módulos separada da apresentação.

### Feature Modules
Cada funcionalidade tem entrada própria no catálogo. O módulo Mídia importa arquivos locais, mantém catálogo ordenado, expõe nomes/seleção de faixas ao UI e reproduz formatos suportados pelo runtime; a interface apresenta quatro faixas por página e permite selecionar diretamente. Integrações permanece opcional.

### Platform Adapters
A pose do HMD usa Input System TrackedPoseDriver. No início, o app solicita TrackingOriginModeFlags.Floor ao XRInputSubsystem; se o runtime não disponibilizar Floor, registra um aviso e mantém o modo padrão. O estado do dispositivo consulta somente SystemInfo e Unity XR Input Devices. A página de monitor exibe FPS do app calculado por tempo entre frames e tenta obter refresh rate, tempo de GPU e contagem de frames perdidos por XRDisplaySubsystem. A contagem de frames perdidos é consultada a cada frame porque a API informa o número desde a atualização anterior; o texto na interface é atualizado em intervalos maiores. Todo valor não suportado é explicitamente marcado como indisponível.

### Data
SettingsStore salva AppSettings em JSON em Application.persistentDataPath. O modelo normaliza valores antes de carregar ou gravar. O schema atual é 2; arquivos anteriores ao schema 2 recebem háptica ativada como padrão para manter o comportamento original.

### Integrations
Serviços externos são opcionais e isolados. Não há chaves, tokens ou credenciais no repositório.

## Renderização URP

O manifesto instala URP 17.1.0. O menu App Quest 3S > Configure URP for Quest cria um UniversalRendererData e um UniversalRenderPipelineAsset, desliga HDR e sombras em tempo real, usa escala 1.0 e MSAA 2x, e atribui o asset como pipeline padrão. O comando Generate Starter Scene chama essa configuração automaticamente.

Esses valores são uma base inicial de desempenho, não uma certificação de performance. Eles precisam ser medidos no Quest 3S e ajustados com profiling real. O gerador também cria um material URP em Assets/App/Resources; AppBootstrap clona esse material em runtime, garantindo que o shader seja referenciado por um asset incluído no build.

## Estrutura principal

UnityProject/
  Assets/App/Scripts/
    Persistence/
    UI/
    XR/
    Modules/
    Media/
    AppBootstrap.cs
  Assets/App/Editor/
  Assets/Plugins/Android/QuestMedia.androidlib/
  Packages/manifest.json
  ProjectSettings/ProjectVersion.txt
  docs/UNITY_SETUP.md

## Limites do Quest

O fato de Horizon OS ser baseado em Android não concede acesso irrestrito a hardware, métricas privadas ou estado de outros aplicativos. Antes de implementar sensores, execução em segundo plano, telemetria ou comunicação inter-app, verificar API pública, permissões, política da Meta e comportamento real no Quest 3S.

O aplicativo é uma experiência imersiva independente. Não há promessa de que ele rode por cima do VRChat ou de outro aplicativo imersivo.

## Desempenho

- Preferir geometria simples, materiais compartilhados e iluminação limitada.
- Evitar pós-processamento caro, transparências excessivas e alocações por frame.
- Medir CPU, GPU, memória, temperatura e estabilidade no Quest real.
- Manter módulos opcionais isolados para que falhas de rede não impeçam a inicialização.

## Testabilidade

O workflow do GitHub valida arquivos, JSON e XML. Isso não compila scripts Unity. Cinco testes EditMode cobrem normalização, persistência e migração do SettingsStore/AppSettings. Eles precisam ser executados no Unity Test Runner. Testes PlayMode, build Android e validação manual no Quest 3S ainda são necessários.
