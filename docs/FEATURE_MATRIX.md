# Matriz de funcionalidades

Estados:
- **Implementado no repositório:** existe código-fonte, ainda sujeito a compilação e teste.
- **Em investigação:** depende de uma API, permissão, serviço ou comportamento do Horizon OS.
- **Não implementado:** ainda não existe implementação funcional.
- **Validado no Quest:** testado em hardware real Quest 3S.

| Área | Recurso | Prioridade | Estado | Observações |
|---|---|---:|---|---|
| Experiência | Shell de ambiente VR próprio | P0 | Implementado no repositório | Ambiente procedural e painel central |
| Experiência | Painéis 3D interativos | P0 | Implementado no repositório | Botões com collider e raios dos controles |
| XR | Pose do HMD por OpenXR/Input System | P0 | Implementado no repositório | Requer OpenXR e Input System configurados no Editor |
| Navegação | Home, módulos e páginas | P0 | Implementado no repositório | Seleção pelo gatilho dos controles |
| Dados | Preferências locais em JSON | P0 | Implementado no repositório | Tema e escala da interface |
| Informação | Relógio e data local | P1 | Implementado no repositório | Funciona sem internet |
| Dispositivo | Modelo, sistema e bateria | P1 | Implementado no repositório | Valores podem ser indisponíveis; depende das APIs expostas |
| Personalização | Dois temas e escala da UI | P1 | Implementado no repositório | Preferências persistidas localmente |
| Mídia | Interface do módulo | P1 | Implementado no repositório | Tela informativa; não reproduz áudio ainda |
| Mídia | Seletor de arquivos e playback | P1 | Não implementado | Exige implementação e validação Android |
| Mídia | Spotify e letras sincronizadas | P2 | Em investigação | Dependem de APIs oficiais, autenticação e direitos aplicáveis |
| Informação | Clima | P2 | Em investigação | Requer provedor, conectividade e localização/cidade configurada |
| Interação | Hand tracking | P2 | Em investigação | Não integrado na base atual |
| Tracking | Rastreamento corporal avançado | P3 | Em investigação | Depende de hardware, runtime e APIs disponíveis no Quest 3S |
| Integração | OSC e comunicação com outros apps | P3 | Em investigação | Opcional; não é requisito do funcionamento central |
| Sistema | Métricas completas de CPU/GPU/temperatura | P3 | Em investigação | Não presumir acesso a telemetria privada |
| Multitarefa | Painel sobre outro app imersivo | P3 | Em investigação | Não prometido; depende dos recursos e políticas do Horizon OS |

## Regra de lançamento

Nenhum item pode ser anunciado como pronto antes de compilar, testar e validar as permissões e políticas aplicáveis. O estado **Validado no Quest** só pode ser usado depois de teste no hardware real.
