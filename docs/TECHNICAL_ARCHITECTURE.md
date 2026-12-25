# Arquitetura técnica

## Plataforma

- Alvo inicial: Meta Quest 3S.
- Runtime: Meta Horizon OS.
- Engine: Unity 6.1 ou posterior.
- XR provider: Unity OpenXR Plugin 1.15.1.
- Input System: 1.14.2.
- XR Plug-in Management: 4.5.0.
- Build: Android ARM64 / IL2CPP.

A Meta recomenda Unity OpenXR Plugin para novos projetos e identifica o Oculus XR Plugin como depreciado. O runtime OpenXR deve ser habilitado no perfil Android/Meta Quest do Editor.

## Camadas

### Presentation
Cena imersiva, iluminação, painéis espaciais, textos e feedback visual. O shell é criado proceduralmente por AppBootstrap para que a primeira cena tenha dependências mínimas.

### Interaction
WorldUiRaycaster lê posição, rotação e gatilho dos controles XR e executa seleção por Physics.Raycast. WorldButton encapsula hover e ação.

### Application Core
AppBootstrap coordena ciclo de vida, navegação, tema e criação da interface. O catálogo AppModuleCatalog mantém a lista de módulos separada da apresentação.

### Feature Modules
Cada funcionalidade tem entrada própria no catálogo e pode evoluir sem alterar a arquitetura de navegação. Neste estágio, Mídia e Integrações são telas de estado, não implementações completas.

### Platform Adapters
A pose do HMD usa Input System TrackedPoseDriver. O estado do dispositivo consulta apenas SystemInfo e Unity XR Input Devices; todo valor não fornecido pela API é apresentado como indisponível.

### Data
SettingsStore salva AppSettings em JSON em Application.persistentDataPath. O modelo normaliza valores antes de carregar ou gravar.

### Integrations
Integrações externas ficam opcionais e isoladas. Não há chaves, tokens ou credenciais no repositório.

## Estrutura principal

UnityProject/
  Assets/App/Scripts/
    Persistence/
    UI/
    XR/
    Modules/
    AppBootstrap.cs
  Assets/App/Editor/
  Packages/manifest.json
  ProjectSettings/ProjectVersion.txt
  docs/UNITY_SETUP.md

## Limites do Quest

O fato de Horizon OS ser baseado em Android não concede acesso irrestrito a hardware, métricas privadas ou estado de outros aplicativos. Antes de implementar qualquer sensor, execução em segundo plano, leitura de bateria, telemetria ou comunicação inter-app, verificar API pública, permissões, política da Meta e comportamento real no Quest 3S.

O aplicativo é uma experiência imersiva independente. Não há promessa de que ele rode por cima do VRChat ou de outro aplicativo imersivo.

## Desempenho

- Preferir geometria simples, materiais econômicos e iluminação limitada.
- Evitar pós-processamento caro, transparências excessivas e alocações por frame.
- Medir CPU, GPU, memória, temperatura e estabilidade no Quest real.
- Manter módulos opcionais isolados para que falhas de rede não impeçam a inicialização.

## Testabilidade

O workflow do GitHub valida arquivos e JSON. Isso não compila scripts Unity. Testes EditMode/PlayMode, build Android e validação manual no Quest 3S ainda são etapas necessárias.
