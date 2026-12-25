# Matriz de funcionalidades

Estados:
- **Planejado:** faz parte da visão, mas não foi validado.
- **Em investigação:** requer checagem de API, licença, permissão ou compatibilidade.
- **Implementável:** existe caminho técnico plausível, pendente de implementação e teste.
- **Validado:** testado no Quest 3S.
- **Bloqueado:** não há caminho público adequado no momento.

| Área | Recurso | Prioridade | Estado inicial | Observações |
|---|---|---:|---|---|
| Experiência | Ambiente VR próprio | P0 | Implementável | Cena imersiva dedicada |
| Experiência | Painéis 3D interativos | P0 | Implementável | Controles primeiro; mãos depois |
| Navegação | Home, voltar, fechar e configurações | P0 | Implementável | Base de todo o aplicativo |
| Dados | Preferências locais | P0 | Implementável | JSON no MVP |
| Personalização | Temas e perfis | P1 | Planejado | Depois da navegação básica |
| Informação | Relógio local | P1 | Implementável | Sem serviço externo |
| Dispositivo | Nível de bateria | P1 | Em investigação | Validar API e permissão no Horizon OS |
| Mídia | Reprodução de arquivos locais | P1 | Em investigação | Validar codecs e acesso a arquivos |
| Mídia | Controles de serviços musicais | P2 | Em investigação | Exige API oficial compatível com Quest |
| Mídia | Letras sincronizadas | P2 | Em investigação | Depende do provedor e de direitos/licença |
| Informação | Clima | P2 | Em investigação | Internet e provedor/API |
| Interação | Hand tracking | P2 | Em investigação | Validar suporte e experiência |
| Tracking | Rastreamento corporal avançado | P3 | Em investigação | Depende de hardware, runtime e APIs suportadas |
| Integração | OSC/rede | P3 | Em investigação | Opcional; não é requisito do app |
| Integração | Recursos específicos de VRChat | P3 | Em investigação | Integração opcional, sem definir o produto |
| Sistema | Métricas completas de CPU/GPU/temperatura do headset | P3 | Em investigação | Não presumir acesso a telemetria privada do sistema |
| Multitarefa | Exibir painel sobre outro app imersivo | P3 | Em investigação | Não prometer; depende das APIs e das regras do Horizon OS |

## Regra de lançamento

Um item só pode ser anunciado como disponível depois de:
- implementação concluída;
- testes automatizados aplicáveis;
- teste manual no Quest 3S;
- verificação de permissões e políticas;
- documentação de limitações conhecidas.
