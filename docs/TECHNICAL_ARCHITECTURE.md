# Arquitetura técnica

## 1. Plataforma

- Alvo inicial: Meta Quest 3S.
- Runtime: Meta Horizon OS.
- Engine: Unity 6.1+.
- XR provider: Unity OpenXR Plugin.
- Meta XR SDK: adicionar apenas os pacotes necessários para recursos específicos do dispositivo.
- Build: Android ARM64.

A documentação atual da Meta recomenda o Unity OpenXR Plugin para novos projetos e indica Unity 6 ou posterior. O Oculus XR Plugin é legado/depreciado; não será a base de um projeto novo.

## 2. Camadas

### Presentation
Responsável pelo espaço virtual, cenas, painéis, animações, feedback visual e navegação. Não deve conter regras de negócio ou chamadas diretas a serviços externos.

### Interaction
Abstrai entrada por controles e mãos. A lógica da interface deve receber ações normalizadas, por exemplo Select, Back, Open, Close e Scroll, sem depender diretamente de um modelo específico de controle.

### Application Core
Gerencia ciclo de vida dos módulos, navegação, eventos internos, preferências e estado da aplicação.

### Feature Modules
Cada ferramenta é um módulo isolado. Um módulo declara seus requisitos, estado e serviços necessários. Módulos opcionais não podem impedir o início do aplicativo quando indisponíveis.

### Platform Adapters
Camada que encapsula APIs Android/Horizon OS, OpenXR e recursos Meta. Retorna estados explícitos, incluindo Unsupported, PermissionDenied e Unavailable, em vez de inventar dados.

### Data
Configurações e dados pequenos podem começar em JSON local. SQLite poderá ser adotado quando houver necessidade real de consultas relacionais, histórico ou coleções maiores.

### Integrations
Serviços de terceiros ficam atrás de interfaces próprias. Tokens não serão embutidos no repositório. Cada integração deverá documentar autenticação, permissões, disponibilidade no Quest e dependência de internet.

## 3. Estrutura de diretórios proposta

UnityProject/
  Assets/
    App/
      Art/
      Audio/
      Materials/
      Prefabs/
      Scenes/
      Scripts/
        Application/
        Core/
        Interaction/
        Modules/
        Platform/
        UI/
      Settings/
    Tests/
      EditMode/
      PlayMode/
  Packages/
  ProjectSettings/
docs/

## 4. Módulos iniciais

- Home: espaço de entrada e navegação.
- Settings: preferências, acessibilidade e perfis.
- Media: reprodução de mídia local e avaliação de integrações oficiais.
- Device: informações do headset expostas por APIs públicas.
- Information: relógio e informações online opcionais.
- Integrations: conectores opcionais de rede e serviços externos.

Cada módulo deve poder ser desativado sem quebrar a inicialização do app.

## 5. Dados e privacidade

- Preferências locais por padrão.
- Separar configurações de cache e dados de usuário.
- Validar dados carregados antes de aplicá-los.
- Tratar indisponibilidade de rede como estado normal.
- Nunca guardar tokens, senhas ou chaves privadas em arquivos versionados.
- Solicitar somente permissões necessárias para uma função claramente identificada.

## 6. Limites importantes do Quest

O fato de o Horizon OS ser baseado em Android não significa que um app comum tenha acesso irrestrito ao hardware ou ao estado de outros aplicativos.

Antes de implementar qualquer leitura de bateria, métricas de sistema, sensores, estado de outros apps, execução em segundo plano ou comunicação inter-app, verificar:
1. existência de API pública;
2. permissões disponíveis para apps de terceiros;
3. política e requisitos de distribuição da Meta;
4. comportamento real no Quest 3S.

O aplicativo é uma experiência imersiva independente. Não será prometido que ele rode por cima do VRChat ou de outro app imersivo. Multitarefa e janelas espaciais são capacidades do sistema e devem ser tratadas separadamente da execução do app em modo imersivo.

## 7. Desempenho e qualidade

- Começar com URP e conteúdo visual otimizado para mobile XR.
- Evitar pós-processamento caro, transparências excessivas e muitos elementos móveis simultâneos.
- Usar pooling para elementos repetidos.
- Reduzir alocações por frame.
- Medir CPU, GPU, memória e temperatura no hardware real.
- Incluir estados de carregamento, erro, permissão negada e recurso não suportado.
- Usar cenas e módulos pequenos para facilitar testes.

## 8. Testabilidade

- Serviços de plataforma acessados por interfaces.
- Regras do núcleo testáveis sem headset.
- Testes EditMode para lógica e persistência.
- Testes PlayMode para navegação e ciclo de vida.
- Validação manual no Quest 3S antes de marcar recursos como validados.
