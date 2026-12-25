# Matriz de funcionalidades

Estados:
- **Implementado no repositório:** existe código-fonte; ainda precisa de compilação e teste.
- **Em investigação:** depende de API, permissão, serviço ou comportamento do Horizon OS.
- **Não implementado:** ainda não há implementação funcional.
- **Validado no Quest:** testado em hardware real Quest 3S.

| Área | Recurso | Prioridade | Estado | Observações |
|---|---|---:|---|---|
| Experiência | Ambiente VR próprio | P0 | Implementado no repositório | Cena procedural, malha combinada de pontos, halos orbitais animados e moldura holográfica |
| Experiência | Painéis 3D interativos | P0 | Implementado no repositório | Botões, colliders e hover |
| XR | Pose do HMD | P0 | Implementado no repositório | Requer OpenXR e Input System configurados |
| Navegação | Seleção, voltar e recentralizar | P0 | Implementado no repositório | Gatilho, botão secundário e botão de recentralização para o campo de visão atual |
| Build | ARM64, IL2CPP, Android API 32/34 | P0 | Implementado no repositório | Valores de base configurados pelo Editor script |
| Dados | Preferências locais | P0 | Implementado no repositório | Tema, escala e háptica em JSON |
| Qualidade | Testes Edit Mode para SettingsStore, AppSettings e catálogo de módulos | P0 | Implementado no repositório | Quinze testes/casos escritos; ainda não executados no Unity Test Runner |
| Informação | Relógio, data, dia da semana e fuso | P1 | Implementado no repositório | Atualização em tempo real e sem internet |
| Dispositivo | Modelo, sistema, bateria, controladores, conectividade e tempo de sessão | P1 | Implementado no repositório | Tempo da sessão medido pelo relógio monotônico do app; dados do dispositivo limitados às APIs expostas |
| Monitor | FPS do app, refresh rate, GPU time e frames perdidos | P1 | Implementado no repositório | Estatísticas opcionais do XR runtime; podem ficar indisponíveis |
| Personalização | Dois temas, escala de UI e háptica | P1 | Implementado no repositório | Preferências locais; háptica pode ser desativada |
| Mídia | Seletor Android e importação local | P1 | Implementado no repositório | ACTION_OPEN_DOCUMENT, MP3/WAV/OGG, até 100 MB |
| Mídia | Playback local | P1 | Implementado no repositório | AudioClip comprimido em memória; falta validar no Quest |
| Mídia | Biblioteca paginada e seleção direta | P1 | Implementado no repositório | Lista local de faixas com navegação e seleção por controle VR |
| Mídia | Play/Pause, anterior/próxima, busca ±10 s, parar e volume | P1 | Implementado no repositório | Interface básica; sem playlist visual avançada |
| Mídia | Capas, metadados e busca na biblioteca | P2 | Não implementado | Próxima evolução do módulo |
| Mídia | Streaming e letras sincronizadas | P2 | Em investigação | Dependem de API oficial, autenticação e direitos aplicáveis |
| Informação | Clima | P2 | Em investigação | Provedor online e conectividade |
| Interação | Hand tracking | P2 | Em investigação | Não integrado |
| Tracking | Rastreamento corporal avançado | P3 | Em investigação | Depende de hardware, runtime e APIs disponíveis |
| Integração | OSC e comunicação inter-app | P3 | Em investigação | Opcional, sem dependência do app |
| Sistema | Métricas completas de CPU/GPU/temperatura | P3 | Em investigação | Não presumir acesso a telemetria privada |
| Multitarefa | Sobreposição sobre outro app imersivo | P3 | Em investigação | Não prometida; depende de APIs e políticas Horizon OS |

## Regra de lançamento

Nenhum item será anunciado como disponível antes de compilar, testar e validar permissões e políticas aplicáveis. O estado **Validado no Quest** só será usado após teste no headset real.
