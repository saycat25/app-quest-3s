# Configuração do Unity e geração do APK

## Requisitos

- Unity Editor 6.1 ou posterior.
- Android Build Support, Android SDK & NDK Tools e OpenJDK instalados pelo Unity Hub.
- Meta Quest 3S para teste final em hardware.
- Os pacotes do Unity são resolvidos pelo Package Manager usando Packages/manifest.json.

A Meta recomenda Unity OpenXR Plugin para projetos novos; o Oculus XR Plugin está depreciado.

## Abrir o projeto

1. No Unity Hub, selecione Add > Add project from disk.
2. Escolha a pasta UnityProject deste repositório.
3. Abra com Unity 6.1 ou posterior.
4. Aguarde o Package Manager resolver Input System, XR Plug-in Management e OpenXR.

O arquivo ProjectVersion.txt registra a versão-base 6000.1.0f1. Uma versão Unity 6.1 compatível ou posterior pode abrir o projeto e atualizar os metadados quando necessário.

## Configuração XR obrigatória

1. Abra Edit > Project Settings > XR Plug-in Management.
2. Instale XR Plug-in Management caso o Unity solicite.
3. Na aba Android, habilite OpenXR.
4. Abra OpenXR > Android e selecione o perfil Meta Quest quando ele estiver disponível.
5. Revise as validações do XR Plug-in Management e corrija os itens obrigatórios.
6. Em Player > Other Settings, selecione Input System Package (New) ou Both em Active Input Handling. Reinicie o Editor se solicitado.
7. Em File > Build Profiles, habilite Meta Quest quando essa plataforma estiver disponível na instalação do Editor; caso contrário, use Android como alvo de build.
8. Confirme arquitetura ARM64 e backend IL2CPP.

Os nomes e a localização de algumas opções podem variar entre versões do Unity e dos pacotes Meta. Use o Project Setup Tool da Meta quando ele estiver instalado e siga as validações mostradas para Android/Quest.

## Gerar a cena inicial

1. Com o projeto aberto, abra o menu App Quest 3S.
2. Selecione Generate Starter Scene.
3. O Editor cria Assets/App/Scenes/Main.unity e registra a cena em Build Settings.
4. A cena instancia o ambiente 3D, a câmera XR, os raios dos controles e os painéis em tempo de execução.

## Gerar APK

1. Confira primeiro as configurações XR e Android.
2. No menu App Quest 3S, selecione Build Android APK.
3. O arquivo será escrito em Builds/AppQuest3S.apk quando o Android Build Support estiver configurado corretamente.

## Limites conhecidos desta fundação

- Esta é uma primeira versão funcional da navegação e do shell espacial; ainda precisa de teste real no Quest 3S.
- A leitura de bateria usa apenas valores que Unity/OpenXR/Android expõem. Pode aparecer como indisponível.
- O módulo Mídia ainda não reproduz arquivos nem conecta serviços musicais.
- Clima, letras sincronizadas, Spotify, tracking corporal avançado e integrações de outros aplicativos não estão implementados neste build.
- Não há promessa de sobreposição do aplicativo por cima de outro app imersivo.
- A cena e o APK devem ser validados no hardware antes de declarar o projeto pronto para distribuição.

## Referências oficiais

- Meta: Project Setup — https://developers.meta.com/vr/documentation/unity/unity-project-setup/
- Meta: Manual Project Setup — https://developers.meta.com/vr/documentation/unity/unity-tutorial-hello-world-manual-steps/
- Meta: Unity and OpenXR Compatibility — https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility/
- Unity: Tracked Pose Driver — https://docs.unity.cn/Packages/com.unity.inputsystem@1.14/api/UnityEngine.InputSystem.XR.TrackedPoseDriver.html
