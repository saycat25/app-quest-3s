# Configuração do Unity e geração do APK

## Requisitos

- Unity Editor 6.1 ou posterior.
- Android Build Support, Android SDK & NDK Tools e OpenJDK instalados pelo Unity Hub.
- Unity Package Manager autenticado.
- Meta Quest 3S para teste final em hardware.

## Pacotes declarados

O `Packages/manifest.json` já declara as versões de referência:

- Unity OpenXR Plugin 1.15.1.
- XR Plug-in Management 4.5.0.
- Input System 1.14.2.
- Universal Render Pipeline 17.1.0.
- Meta XR All-in-One SDK 210.0.
- Módulos de UnityWebRequest necessários ao carregamento de áudio.

O manifesto também declara o registry scoped `https://npm.developer.oculus.com` para o escopo `com.meta.xr.sdk`. O pacote Meta é um asset sujeito aos termos de licença da Meta; o Package Manager pode solicitar autenticação ou aceitação de termos. Não contorne autenticação nem termos de licença: use o fluxo oficial de instalação pelo Unity/Asset Store quando solicitado.

## Abrir o projeto

1. No Unity Hub, selecione Add > Add project from disk.
2. Escolha a pasta UnityProject deste repositório.
3. Abra com Unity 6.1 ou posterior.
4. Aguarde o Package Manager resolver as dependências.
5. Se o pacote Meta XR não resolver automaticamente, entre na conta Unity no Package Manager e siga o fluxo oficial da Meta para instalar o pacote All-in-One.

## Configuração XR obrigatória

1. Abra Edit > Project Settings > XR Plug-in Management.
2. Instale XR Plug-in Management caso o Unity solicite.
3. Habilite OpenXR para Standalone e para Android/Meta Quest.
4. Em OpenXR Feature Groups, habilite o grupo Meta XR para Standalone e Android.
5. Abra Window > Meta > Tools > Project Setup Tool.
6. Revise os itens obrigatórios e execute as correções recomendadas para as plataformas alvo.
7. Em Player > Other Settings, selecione Input System Package (New) ou Both em Active Input Handling. Reinicie o Editor se solicitado.
8. Em File > Build Profiles, habilite a plataforma Meta Quest. Se ela não estiver disponível no Editor instalado, use Android conforme a documentação da Meta.
9. Confirme arquitetura ARM64 e backend IL2CPP.

Os nomes e a localização de algumas opções podem variar entre versões do Unity e dos pacotes Meta. Siga as validações que o Project Setup Tool apresentar.

## Configurar URP e gerar cena

1. Abra o menu App Quest 3S.
2. Selecione Configure URP for Quest para criar o renderer e o asset URP.
3. Selecione Generate Starter Scene. Esse comando também garante que a configuração URP exista, cria Assets/App/Scenes/Main.unity e registra a cena em Build Settings.
4. O comando configura o identificador de aplicação, versão 0.1.0, bundle version code 1, Android ARM64 e IL2CPP. Na tela de Configurações do app há também um controle para recentralizar o painel na direção atual do headset.

Os assets URP são gravados em Assets/App/Settings/Rendering. O gerador também cria Assets/App/Resources/AppBaseMaterial.mat, que preserva o shader URP Lit no build e serve como base dos materiais do ambiente. O pipeline inicial usa HDR desligado, MSAA 2x e sem sombras em tempo real; esses valores precisam de profiling no hardware real. O ambiente combina os pontos luminosos em uma malha para reduzir objetos e renderers independentes.

O gerador aplica minSdkVersion 32 e targetSdkVersion 34 conforme a tabela atual da Meta para apps imersivos. A Meta recomenda mínimo 32, aceita atualmente 29–34 e define API 34 como alvo para novos apps criados no Developer Dashboard a partir de 15 de janeiro de 2027.

## Importação e reprodução de áudio local

O módulo Mídia usa o seletor de documentos Android (ACTION_OPEN_DOCUMENT). A pessoa escolhe um arquivo e o aplicativo copia o conteúdo para o armazenamento privado do app; não é solicitado acesso amplo ao armazenamento.

Formatos aceitos na implementação atual: MP3, WAV e OGG, com limite de 100 MB por arquivo. A interface tem Play/Pause, faixa anterior/próxima e volume.

O plugin Android fica em:
`Assets/Plugins/Android/QuestMedia.androidlib/`

Estrutura:
- `src/main/AndroidManifest.xml`
- `src/main/java/com/appquest3s/media/MediaPicker.java`
- `src/main/java/com/appquest3s/media/MediaPickerActivity.java`

O plugin usa o formato Android Library documentado pelo Unity. O build.gradle declara explicitamente o namespace `com.appquest3s.media` para compatibilidade com Android Gradle Plugin moderno. A importação e a reprodução ainda precisam ser compiladas e testadas no Quest 3S.

## Executar testes Edit Mode

1. Abra Window > General > Test Runner (ou Window > Test Runner, dependendo da versão).
2. Selecione EditMode.
3. Execute os testes do assembly QuestApp.EditModeTests.
4. Confirme os sete casos de teste em AppSettingsTests.cs.
5. Corrija falhas antes de gerar o APK.

O projeto inclui Unity Test Framework 1.4.6. Os quinze testes/casos verificam persistência, normalização de configurações, integridade do catálogo modular e interação de botões; eles não substituem testes de interação, XR ou mídia no Quest.

## Gerar APK

1. Confira as configurações XR, as validações Meta e a plataforma Android/Meta Quest.
2. Gere a cena inicial no menu App Quest 3S, caso ainda não exista.
3. Selecione App Quest 3S > Build Android APK.
4. O arquivo será escrito em Builds/AppQuest3S.apk quando Android Build Support e OpenXR estiverem configurados corretamente.

## Checklist de versão

Antes de chamar uma build de beta ou release, siga [docs/RELEASE_CHECKLIST.md](../../docs/RELEASE_CHECKLIST.md). O checklist separa configuração, testes no Unity, validação em Quest 3S e requisitos de distribuição.

## Limites conhecidos

- O código do shell imersivo e dos módulos ainda precisa de compilação e teste real no Quest 3S.
- A leitura de bateria usa apenas valores que Unity/OpenXR/Android expõem. Pode aparecer como indisponível.
- Playback depende dos codecs suportados pelo runtime Android.
- Streaming, letras sincronizadas, clima, hand tracking e tracking corporal avançado ainda não estão implementados.
- Não há promessa de sobreposição por cima de outro aplicativo imersivo.
- O APK deve ser validado em hardware antes de declarar o projeto pronto para distribuição.

## Referências oficiais

- Meta: Project Setup — https://developers.meta.com/vr/documentation/unity/unity-project-setup/
- Meta: XR Plugin Management — https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/
- Meta: Manual Project Setup — https://developers.meta.com/vr/documentation/unity/unity-tutorial-hello-world-manual-steps/
- Meta XR All-in-One SDK — https://developers.meta.com/vr/downloads/package/meta-xr-sdk-all-in-one-upm/
- Unity: Android Library Plugins — https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/plugins-for/plugin-types/aarplugins/library-plugin-create
- Unity: Tracked Pose Driver — https://docs.unity.cn/Packages/com.unity.inputsystem@1.14/api/UnityEngine.InputSystem.XR.TrackedPoseDriver.html
