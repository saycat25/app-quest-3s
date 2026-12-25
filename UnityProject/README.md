# Unity Project — App Quest 3S

Este diretório contém o projeto Unity para o aplicativo standalone.

## Primeiro uso

Leia [docs/UNITY_SETUP.md](docs/UNITY_SETUP.md), abra esta pasta pelo Unity Hub usando Unity 6.1 ou posterior, aguarde o Package Manager resolver os pacotes e siga a configuração OpenXR/Meta Quest.

Depois, use o menu **App Quest 3S > Generate Starter Scene**. Esse comando cria os assets URP de baixo custo e a cena inicial.

## O que já existe no código

- Ambiente imersivo procedural e interface espacial.
- Câmera XR com pose do HMD.
- Raios de interação dos controles, seleção e voltar.
- Navegação entre Home, módulos, informações, dispositivo e configurações.
- Preferências locais e dois temas.
- Importação de áudio via seletor de documentos Android.
- Reprodução de MP3, WAV e OGG, com Play/Pause, anterior/próxima, busca de ±10 segundos e volume.
- Comandos do Editor para configurar URP, gerar a cena e solicitar build Android.

## Estrutura

- Assets/App/Scripts: código de execução e módulos.
- Assets/App/Editor: ferramentas do Editor.
- Assets/Plugins/Android/QuestMedia.androidlib: integração do seletor de arquivos.
- Packages/manifest.json: dependências e registry Meta XR.
- ProjectSettings/ProjectVersion.txt: versão-base do Editor.
- docs/UNITY_SETUP.md: configuração completa.

**O APK ainda não foi compilado nem validado em Quest 3S.** Spotify, letras sincronizadas, clima, hand tracking e tracking avançado ainda estão pendentes.
