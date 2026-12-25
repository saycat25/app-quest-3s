# App Quest 3S

Aplicativo de realidade virtual independente para execução nativa no Meta Quest 3S. O produto tem identidade e ferramentas próprias; não é um companheiro virtual, assistente, mod do VRChat ou cliente dependente de PC.

## Estado do projeto

O repositório contém uma base Unity com uma primeira implementação do aplicativo:

- ambiente 3D procedural e painel espacial;
- câmera XR com pose do HMD;
- raios de interação, gatilho para selecionar, botão secundário para voltar e recentralização da interface;
- navegação entre páginas e catálogo modular;
- relógio, data, tempo de sessão e informações básicas do dispositivo quando fornecidas pelas APIs;
- preferências locais de tema e escala;
- importação de áudio pelo seletor de documentos Android, sem acesso amplo ao armazenamento;
- biblioteca de áudio local paginada, seleção direta de faixas, reprodução MP3/WAV/OGG, controle de volume e avanço/retrocesso de 10 segundos;
- configuração automática de URP e ferramenta do Editor para gerar a cena e solicitar uma build Android;
- quinze testes/casos Edit Mode para preferências locais e catálogo de módulos, além da verificação estática de estrutura, manifesto e XML.

**Ainda não é uma versão final pronta para distribuição.** O projeto precisa ser aberto no Unity, configurado para OpenXR/Meta Quest, compilado e testado em um Quest 3S real. Spotify, letras sincronizadas, clima, hand tracking e tracking corporal avançado ainda não estão implementados.

## Abrir o projeto

Abra a pasta `UnityProject` pelo Unity Hub usando Unity 6.1 ou posterior. Siga [Unity Setup](UnityProject/docs/UNITY_SETUP.md) e [Implementation Status](docs/IMPLEMENTATION_STATUS.md).

## Documentação

- [Definição do produto](docs/PRODUCT_DEFINITION.md)
- [Arquitetura técnica](docs/TECHNICAL_ARCHITECTURE.md)
- [Matriz de funcionalidades](docs/FEATURE_MATRIX.md)
- [Plano de desenvolvimento](docs/ROADMAP.md)
- [Estado real da implementação](docs/IMPLEMENTATION_STATUS.md)
- [Checklist para beta e distribuição](docs/RELEASE_CHECKLIST.md)
- [Histórico de versões](CHANGELOG.md)
- [Configuração do Unity e geração do APK](UnityProject/docs/UNITY_SETUP.md)

## Versão atual

Versão-base do produto: **0.1.0 em desenvolvimento**. O número de versão não significa que exista um APK compilado ou uma versão pronta para distribuição.

## Tecnologia-base

- Unity 6.1+
- Universal Render Pipeline 17.1.0
- Unity OpenXR Plugin 1.15.1
- Meta XR All-in-One SDK 210.0
- Unity Input System 1.14.2
- XR Plug-in Management 4.5.0
- Android ARM64 / IL2CPP

As versões estão declaradas em `UnityProject/Packages/manifest.json`. A configuração XR precisa ser habilitada e verificada no Editor conforme as instruções atuais da Meta.

## Validação

O workflow do GitHub executa verificações estáticas da estrutura, XML e manifesto. Isso não substitui compilação C#, configuração OpenXR, execução dos testes Edit Mode, geração do APK ou testes no hardware real.
