# Estado real da implementação

Atualizado em 25 de dezembro de 2026.

## Implementado no repositório

- Projeto Unity separado em UnityProject.
- Manifesto inicial de pacotes para Input System, XR Plug-in Management e OpenXR.
- Assembly definition de runtime.
- Modelo de preferências locais em JSON, com normalização e gravação usando arquivo temporário.
- Paleta de dois temas.
- Catálogo modular com estados explícitos.
- Shell espacial procedural e iluminação simples.
- Câmera XR com Tracked Pose Driver e pose do HMD.
- Raios de interação para os controles Touch, com seleção pelo gatilho.
- Navegação por botão secundário dos controles.
- Páginas Home, Módulos, Mídia, Dispositivo, Informações, Integrações e Configurações.
- Relógio e data locais.
- Modelo e sistema do dispositivo e níveis de bateria quando fornecidos pelas APIs.
- Preferências de tema e escala salvas localmente.
- Importação de arquivos de áudio via Android ACTION_OPEN_DOCUMENT, com cópia para o armazenamento privado.
- Filtro de extensão e limite de importação de 100 MB por arquivo.
- Reprodução local de MP3, WAV e OGG com controles básicos Play/Pause, Next e Stop.
- Plugin Android para abrir o seletor de áudio e notificar o Unity.
- Menu do Editor para gerar cena e solicitar build Android.
- Validador estático de estrutura, manifesto e XML.
- Workflow de CI para executar as verificações estáticas.

## Ainda não implementado

- Interface refinada de biblioteca musical com capas, playlists e busca.
- Controle de volume e faixa anterior.
- Reprodução em background com política de áudio do sistema.
- Integrações autenticadas com serviços de streaming.
- Letras sincronizadas.
- Provedor de clima e localização.
- Hand tracking.
- Recursos de rastreamento corporal avançado.
- Métricas privadas de CPU/GPU/temperatura que não sejam expostas por APIs públicas.
- Onboarding, acessibilidade avançada e gerenciamento completo de perfis.
- Sistema de atualizações e relatórios de falhas.
- Identidade visual final, ícone e materiais de loja.

## Verificações obrigatórias

O código precisa ser importado e compilado pelo Unity Editor. A configuração OpenXR precisa ser habilitada e verificada no perfil Android/Meta Quest. Depois, a cena precisa ser gerada, o APK compilado e testado em um Quest 3S real.

A validação estática do GitHub Actions não compila C#, não configura OpenXR e não comprova o funcionamento no headset.
