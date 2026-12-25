# Checklist de prontidão para versão beta e distribuição

Nenhum item abaixo deve ser marcado como concluído sem evidência de execução.

## Importação e configuração

- [ ] Abrir UnityProject no Unity 6.1 ou posterior.
- [ ] Resolver os pacotes, incluindo Meta XR All-in-One.
- [ ] Confirmar termos e permissões dos pacotes Meta.
- [ ] Configurar OpenXR para Android/Meta Quest e Standalone.
- [ ] Executar as verificações do Meta Project Setup Tool.
- [ ] Executar App Quest 3S > Configure URP for Quest.
- [ ] Executar App Quest 3S > Generate Starter Scene.

## Testes

- [ ] Compilar todos os assemblies C# sem erros.
- [ ] Executar os 15 testes/casos Edit Mode.
- [ ] Testar inicialização e navegação com os dois controles.
- [ ] Testar recentralização em diferentes direções do headset.
- [ ] Testar mudança de tema e persistência de preferências.
- [ ] Testar importação de áudio e formatos MP3/WAV/OGG.
- [ ] Testar troca, pausa, parada, avanço automático e busca de ±10 segundos nas faixas.
- [ ] Testar monitor do dispositivo e estados de dados indisponíveis.
- [ ] Testar sessões longas, retorno de suspensão e encerramento do app.

## Hardware e desempenho

- [ ] Instalar e executar em Meta Quest 3S físico.
- [ ] Medir CPU, GPU, memória, temperatura e estabilidade.
- [ ] Verificar legibilidade e conforto em diferentes posições.
- [ ] Verificar uso de bateria e aquecimento.
- [ ] Confirmar desempenho sem PC, Link ou SteamVR durante a utilização.

## Distribuição

- [ ] Rever permissões Android e política da Meta.
- [ ] Preparar ícone, screenshots e descrição final.
- [ ] Definir política de privacidade se integrações online forem adicionadas.
- [ ] Configurar assinatura de release e armazenamento seguro de keystore.
- [ ] Compilar APK/AAB de release.
- [ ] Validar instalação, atualização e desinstalação.
- [ ] Confirmar requisitos de publicação vigentes na data do envio.

## Bloqueios conhecidos no estado atual

A configuração OpenXR, compilação Unity, execução dos 15 testes Edit Mode e testes físicos no Quest 3S ainda não foram realizados. A validação estática do GitHub Actions não substitui essas verificações. Streaming, letras sincronizadas, clima, hand tracking e tracking corporal avançado não fazem parte da implementação atual.
