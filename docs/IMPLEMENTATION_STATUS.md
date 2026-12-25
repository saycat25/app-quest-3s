# Estado real da implementação

Atualizado em 25 de dezembro de 2026.

## Implementado no repositório

- Projeto Unity separado em UnityProject.
- Manifesto inicial de pacotes para Input System, XR Plug-in Management e OpenXR.
- Assembly definition de runtime.
- Modelo de preferências locais em JSON, com validação e gravação temporária antes da substituição do arquivo.
- Paleta com dois temas.
- Catálogo modular com estados explícitos.
- Shell 3D criado em tempo de execução.
- Cena inicial gerada pelo menu do Editor.
- Câmera com Tracked Pose Driver e bindings de pose do HMD.
- Raios de interação para os controles Touch, com seleção por gatilho.
- Navegação entre páginas Home, Módulos, Mídia, Dispositivo, Informações, Integrações e Configurações.
- Exibição de relógio local.
- Exibição de modelo e sistema do dispositivo e de níveis de bateria quando reportados pelas APIs.
- Preferências de tema e escala da interface salvas localmente.
- Menu do Editor para gerar cena e solicitar build Android.
- Validação estática de estrutura e manifesto.

## Ainda não implementado

- Reprodução efetiva de arquivos de áudio.
- Seletor de arquivos Android e biblioteca de mídia.
- Integrações autenticadas com serviços de streaming.
- Letras sincronizadas.
- Provedor de clima e localização.
- Hand tracking.
- Recursos de rastreamento corporal.
- Métricas avançadas do sistema que não sejam expostas por APIs públicas.
- Sistema avançado de acessibilidade, tutoriais e onboarding.
- Instalação, atualização e telemetria de falhas.
- Ícone final, arte de loja e identidade visual aprovada.

## Verificação necessária

O código ainda precisa ser importado e compilado pelo Unity Editor. A configuração OpenXR precisa ser habilitada no perfil Android/Meta Quest. Em seguida, a cena precisa ser gerada e o APK precisa ser testado em um Quest 3S real.

A validação estática do GitHub Actions não compila C#, não configura o OpenXR e não comprova o funcionamento no headset.
