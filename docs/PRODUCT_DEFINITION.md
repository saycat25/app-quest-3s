# Definição do produto

## O que estamos construindo

Um aplicativo de realidade virtual nativo e independente para Meta Quest 3S. Ao abrir o aplicativo, a pessoa entra em uma experiência 3D própria, com navegação espacial, painéis flutuantes e ferramentas organizadas em módulos.

O aplicativo deve ter valor por si só, mesmo quando VRChat ou qualquer outro app não estiver instalado ou aberto.

## O que o produto não é

- Não é um companheiro virtual.
- Não é um assistente pessoal com personagem.
- Não é um mod, plugin ou modificação do VRChat.
- Não é um programa Windows transmitido para o headset.
- Não é um aplicativo que exige SteamVR, Link ou Air Link durante o uso.
- Não promete sobrepor sua interface a qualquer outro app imersivo.

## Experiência principal

1. O app inicia em um espaço virtual próprio.
2. A navegação principal apresenta as ferramentas disponíveis.
3. Cada ferramenta abre um painel espacial ou uma área dedicada.
4. A interface aceita controle por Touch Controllers e, quando suportado, mãos.
5. Preferências e dados locais persistem entre sessões.
6. Recursos online podem enriquecer módulos específicos, mas a estrutura principal continua local.

## Categorias de funcionalidades

### Ambiente e navegação
- Espaço 3D de entrada.
- Painéis e cartões interativos.
- Navegação por apontar, selecionar, voltar e fechar.
- Ajustes de conforto, escala e distância da interface.

### Ferramentas locais
- Relógio e informações locais.
- Reprodução de mídia local, sujeita aos formatos suportados.
- Estado básico do dispositivo quando disponibilizado pelas APIs do Horizon OS.
- Configurações, temas, perfis e preferências.
- Biblioteca de módulos e páginas de ferramentas.

### Integrações opcionais
- Serviços externos de música ou mídia, apenas por APIs e SDKs oficiais compatíveis.
- Informações online, como clima, quando houver conectividade e um provedor configurado.
- Comunicação OSC ou outras integrações de rede, como módulos opcionais e sem dependência do funcionamento central.
- Integrações relacionadas a VRChat podem existir como uma categoria opcional, mas não definem a identidade nem o propósito do aplicativo.

## Regras de escopo

Cada recurso recebe um estado na matriz de funcionalidades:
- **Planejado:** desejado, ainda não validado.
- **Em investigação:** depende de teste de API, permissões, serviço ou comportamento do Horizon OS.
- **Implementável:** há uma rota técnica plausível e documentada.
- **Validado:** foi testado em hardware real Quest 3S.
- **Bloqueado:** não há API pública ou permissão adequada para implementá-lo como planejado.

Nenhum recurso será tratado como concluído apenas porque existe uma tela ilustrativa.

## Critérios de sucesso do MVP

- Instala e inicia como aplicativo standalone no Quest 3S.
- Renderiza uma cena VR própria com desempenho estável.
- Permite interagir com a interface usando os controles.
- Inclui navegação funcional entre páginas.
- Salva e restaura preferências localmente.
- Não exige PC, SteamVR ou VRChat para executar suas funções principais.
