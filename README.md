# App Quest 3S

Aplicativo VR independente, desenvolvido para execução nativa no Meta Quest 3S.

## Visão do produto

Este projeto é um **aplicativo**, com identidade, ambiente imersivo e funcionalidades próprias. Não é um companheiro virtual, assistente, mod do VRChat ou painel dependente de PC.

O aplicativo deve funcionar diretamente no headset. Um computador será necessário apenas para desenvolvimento, compilação, depuração e instalação de builds de teste.

## Plataforma e tecnologia-base

- Dispositivo inicial: Meta Quest 3S.
- Sistema: Meta Horizon OS (base Android).
- Engine: Unity 6.1 ou superior.
- XR: Unity OpenXR Plugin, seguindo a recomendação atual da Meta.
- SDKs específicos: Meta XR SDK quando um recurso exigir APIs próprias do Horizon OS.
- Arquitetura: módulos independentes, com interfaces claras entre apresentação, lógica e serviços de plataforma.
- Distribuição de desenvolvimento: build Android ARM64.

As versões finais dos pacotes serão fixadas quando o projeto Unity for inicializado e validado no ambiente de desenvolvimento. Não serão inventadas versões de dependências.

## Princípios

1. **Standalone real:** nenhuma funcionalidade essencial deve exigir um PC ligado.
2. **Produto independente:** o app mantém sua própria navegação, conteúdo e identidade.
3. **Modularidade:** cada funcionalidade pode ser desenvolvida, testada e habilitada separadamente.
4. **Compatibilidade verificável:** recursos dependentes de APIs do sistema ou serviços externos só serão anunciados depois de validados no Quest 3S.
5. **Privacidade:** dados e configurações ficam locais por padrão; serviços online serão opcionais e transparentes.
6. **Desempenho:** interface e efeitos devem respeitar os limites térmicos, de memória e de bateria do headset.

## Documentação

- [Definição do produto](docs/PRODUCT_DEFINITION.md)
- [Arquitetura técnica](docs/TECHNICAL_ARCHITECTURE.md)
- [Matriz de funcionalidades](docs/FEATURE_MATRIX.md)
- [Plano de desenvolvimento](docs/ROADMAP.md)

## Estado atual

**Fase: definição e fundação técnica.** O repositório foi iniciado com a especificação do produto e as decisões arquiteturais. A próxima etapa é criar o projeto Unity, configurar OpenXR para Quest e entregar o primeiro ambiente interativo executável.

## Referências oficiais

- [Desenvolvimento Unity para Meta VR](https://developers.meta.com/vr/documentation/unity/unity-development-overview/)
- [Compatibilidade Unity e OpenXR](https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility/)
- [XR Plugin Management para Meta VR](https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/)
- [Requisitos de desenvolvimento](https://developers.meta.com/vr/documentation/unity/unity-development-requirements/)
