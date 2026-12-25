# Unity Project — App Quest 3S

Este diretório contém o projeto Unity para o aplicativo standalone.

## Primeiro uso

Leia [docs/UNITY_SETUP.md](docs/UNITY_SETUP.md), abra esta pasta pelo Unity Hub usando Unity 6.1 ou posterior, configure OpenXR para Android/Meta Quest e use o menu **App Quest 3S > Generate Starter Scene**.

## O que já existe no código

- Ambiente imersivo procedural e interface 3D.
- Pose XR do HMD e raios de interação dos controles.
- Navegação com seleção e voltar.
- Home, biblioteca de módulos, dispositivo, informações e configurações.
- Preferências locais e temas.
- Importação e reprodução básica de arquivos MP3, WAV e OGG.
- Plugin Android de seletor de áudio.

## Estrutura

- Assets/App/Scripts: código de execução e módulos.
- Assets/App/Editor: ferramentas do Editor para gerar cena e compilar APK.
- Assets/Plugins/Android/QuestMedia.androidlib: integração do seletor de arquivos.
- Packages/manifest.json: dependências Unity.
- ProjectSettings/ProjectVersion.txt: versão-base do Editor.
- docs/UNITY_SETUP.md: configuração detalhada.

**O APK ainda não foi compilado nem validado em Quest 3S.** Serviços de streaming, letras, clima e tracking avançado ainda estão pendentes.
