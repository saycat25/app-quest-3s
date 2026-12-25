# Configuração do Unity e geração do APK

## Requisitos

- Unity Editor 6.1 ou posterior.
- Android Build Support, Android SDK & NDK Tools e OpenJDK instalados pelo Unity Hub.
- Meta Quest 3S para teste final em hardware.
- Pacotes Unity declarados em Packages/manifest.json.

A Meta recomenda Unity OpenXR Plugin para projetos novos; o Oculus XR Plugin está depreciado.

## Abrir o projeto

1. No Unity Hub, selecione Add > Add project from disk.
2. Escolha a pasta UnityProject deste repositório.
3. Abra com Unity 6.1 ou posterior.
4. Aguarde o Package Manager resolver Input System, XR Plug-in Management e OpenXR.

## Configuração XR obrigatória

1. Abra Edit > Project Settings > XR Plug-in Management.
2. Instale XR Plug-in Management caso o Unity solicite.
3. Na aba Android, habilite OpenXR.
4. Abra OpenXR > Android e selecione o perfil Meta Quest quando disponível.
5. Revise as validações do XR Plug-in Management e corrija os itens obrigatórios.
6. Em Player > Other Settings, selecione Input System Package (New) ou Both em Active Input Handling. Reinicie o Editor se solicitado.
7. Em File > Build Profiles, selecione Meta Quest ou Android como alvo de build.
8. Confirme arquitetura ARM64 e backend IL2CPP.

Os nomes e a localização de algumas opções podem variar entre versões do Unity e dos pacotes Meta. Use as ferramentas de configuração da Meta quando disponíveis e siga as validações mostradas para Android/Quest.

## Gerar a cena inicial

1. Com o projeto aberto, abra o menu App Quest 3S.
2. Selecione Generate Starter Scene.
3. O Editor cria Assets/App/Scenes/Main.unity e registra a cena em Build Settings.
4. A cena instancia o ambiente 3D, a câmera XR, os raios dos controles e os painéis em tempo de execução.

## Importação e reprodução de áudio local

O módulo Mídia usa o seletor de documentos Android (ACTION_OPEN_DOCUMENT). A pessoa escolhe um arquivo de áudio e o aplicativo copia o conteúdo para a área privada do próprio app; não é solicitado acesso amplo ao armazenamento.

Formatos aceitos na implementação atual: MP3, WAV e OGG, com limite de 100 MB por arquivo.

O plugin Android fica em:
`Assets/Plugins/Android/QuestMedia.androidlib/`

O módulo Android usa a estrutura Gradle:
- `src/main/AndroidManifest.xml`
- `src/main/java/com/appquest3s/media/MediaPicker.java`
- `src/main/java/com/appquest3s/media/MediaPickerActivity.java`

Essa estrutura segue o formato de Android Library Plugin documentado pelo Unity. A importação e a reprodução ainda precisam ser compiladas e testadas no Quest 3S.

## Gerar APK

1. Confira as configurações XR e Android.
2. No menu App Quest 3S, selecione Build Android APK.
3. O arquivo será escrito em Builds/AppQuest3S.apk quando Android Build Support e OpenXR estiverem corretamente configurados.

## Limites conhecidos

- O shell imersivo e a lógica de navegação ainda precisam de compilação e teste real no Quest 3S.
- A leitura de bateria usa apenas valores que Unity/OpenXR/Android expõem. Pode aparecer como indisponível.
- O módulo Mídia implementa importação e playback locais, mas a compatibilidade de cada arquivo depende dos codecs suportados pelo runtime.
- Spotify, letras sincronizadas, clima, hand tracking e rastreamento corporal avançado ainda não foram implementados.
- Não há promessa de sobreposição do app por cima de outro aplicativo imersivo.
- A cena e o APK devem ser validados no hardware antes de declarar o projeto pronto para distribuição.

## Referências oficiais

- Meta: Project Setup — https://developers.meta.com/vr/documentation/unity/unity-project-setup/
- Meta: Manual Project Setup — https://developers.meta.com/vr/documentation/unity/unity-tutorial-hello-world-manual-steps/
- Meta: Unity and OpenXR Compatibility — https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility/
- Unity: Android Library Plugins — https://docs.unity3d.com/Manual/AndroidAARPlugins.html
- Unity: Tracked Pose Driver — https://docs.unity.cn/Packages/com.unity.inputsystem@1.14/api/UnityEngine.InputSystem.XR.TrackedPoseDriver.html
