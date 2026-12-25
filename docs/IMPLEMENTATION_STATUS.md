# Estado real da implementação

Atualizado em 25 de dezembro de 2026.

## Implementado no repositório

- Projeto Unity independente para Quest 3S.
- Manifesto com Meta XR All-in-One 210.0, Unity OpenXR 1.15.1, Input System 1.14.2, XR Plug-in Management 4.5.0 e URP 17.1.0.
- Registry scoped da Meta XR configurado no manifesto.
- Assembly definition de runtime.
- Modelo de preferências locais em JSON e gravação em arquivo temporário.
- Dois temas e escala de interface salvos localmente; trocar tema reconstrói as cores do ambiente e do painel.
- Catálogo de módulos.
- Shell espacial procedural com malha combinada e animada para pontos luminosos, halos orbitais com movimento sutil e moldura holográfica; o campo visual acompanha a direção inicial do headset.
- Gerador do pipeline URP mobile, material-base em Resources para preservar o shader no APK e configuração padrão do projeto.
- Câmera XR com Tracked Pose Driver, solicitação de origem Floor e pose do HMD.
- Raios de interação para controles Touch, fim do raio no ponto de colisão, hover independente para os dois controles, seleção pelo gatilho com háptica configurável e ação voltar pelo botão secundário.
- Páginas Home, Módulos, Mídia, Dispositivo, Informações, Integrações e Configurações.
- Relógio, data, dia da semana, fuso UTC e conectividade local atualizados em tempo real.
- Modelo, sistema, bateria e controladores quando fornecidos pelas APIs; tempo de sessão desde a inicialização do app; CPU/GPU e memória reportadas; FPS medido pelo app; taxa de atualização e tempo de GPU quando suportados pelo runtime; frames perdidos coletados a cada frame para evitar perda de amostras. Frequência e memória são valores reportados pelo sistema, não medição de carga em tempo real.
- Importação de áudio por Android ACTION_OPEN_DOCUMENT para o armazenamento privado do app; biblioteca VR paginada, seleção direta de faixa e atualização automática após importação.
- Filtro MP3/WAV/OGG e limite de 100 MB por arquivo.
- Playback local com AudioClip comprimido em memória, Play/Pause, faixa anterior/próxima, busca de ±10 segundos, avanço automático, progresso e controles de volume.
- Plugin Android com namespace Gradle explícito, sem dependência de compilação direta com classes Unity e callbacks por reflexão em runtime.
- Menu do Editor para configurar URP, gerar cena, aplicar Android API 32/34, configurar ARM64/IL2CPP, definir versão 0.1.0 e solicitar build Android.
- Quinze testes/casos Edit Mode escritos: sete para normalização, persistência, migração e valores padrão; seis para integridade, unicidade e busca do catálogo de módulos; e dois para callbacks de botões e hover simultâneo de controles. Ainda não foram executados no Unity Test Runner.
- Validador estático e workflow de CI.

## Ainda não implementado

- Biblioteca musical avançada com capas, busca, playlists e metadados.
- Reprodução contínua em background conforme política de áudio do sistema.
- Integrações de streaming autenticadas.
- Letras sincronizadas.
- Provedor de clima e localização.
- Hand tracking.
- Rastreamento corporal avançado.
- Métricas privadas de CPU/GPU/temperatura não expostas por APIs públicas.
- Onboarding, acessibilidade avançada e gerenciamento completo de perfis.
- Sistema de atualizações e relatórios de falhas.
- Identidade visual final, ícone e materiais de loja.

## Versão

O projeto usa o identificador inicial 0.1.0 (em desenvolvimento) e bundle version code 1. Veja [CHANGELOG](../CHANGELOG.md) e [Release Checklist](RELEASE_CHECKLIST.md).

## Verificações obrigatórias

O código precisa ser importado e compilado pelo Unity Editor. Os quinze testes/casos Edit Mode também precisam ser executados no Test Runner; eles foram escritos, mas ainda não foram executados nesta sessão. O Package Manager precisa resolver as dependências Meta XR; o OpenXR precisa ser habilitado e validado nos perfis Standalone e Android/Meta Quest; o Project Setup Tool precisa ser revisado. Depois, a cena precisa ser gerada, o APK compilado e testado em um Quest 3S real.

A validação estática do GitHub Actions não compila C#, não configura OpenXR e não comprova funcionamento no headset.
