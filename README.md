# App Quest 3S

Aplicativo de realidade virtual independente para execução nativa no Meta Quest 3S. O produto tem interface e ferramentas próprias; não é um companheiro virtual, assistente, mod do VRChat ou cliente dependente de PC.

## Estado atual

O repositório agora inclui uma base de projeto Unity e uma primeira implementação do shell imersivo:
- ambiente 3D procedural;
- câmera XR com Tracked Pose Driver;
- raios de seleção para os controles;
- páginas de navegação e catálogo de módulos;
- relógio e informações básicas do dispositivo, quando disponibilizadas;
- configurações locais de tema e escala;
- ferramenta do Editor para gerar cena inicial e solicitar build Android.

**Ainda não é uma versão final pronta para distribuição.** A configuração OpenXR precisa ser confirmada no Unity, e o projeto ainda precisa ser compilado e testado no Quest 3S. Mídia, streaming, letras, clima, tracking corporal e integrações externas seguem em aberto.

## Abrir o projeto

Abra a pasta `UnityProject` pelo Unity Hub usando Unity 6.1 ou posterior. Depois siga [Unity Setup](UnityProject/docs/UNITY_SETUP.md) e [Implementation Status](docs/IMPLEMENTATION_STATUS.md).

## Documentação

- [Definição do produto](docs/PRODUCT_DEFINITION.md)
- [Arquitetura técnica](docs/TECHNICAL_ARCHITECTURE.md)
- [Matriz de funcionalidades](docs/FEATURE_MATRIX.md)
- [Plano de desenvolvimento](docs/ROADMAP.md)
- [Estado real da implementação](docs/IMPLEMENTATION_STATUS.md)
- [Configuração do Unity e geração do APK](UnityProject/docs/UNITY_SETUP.md)

## Tecnologia-base

- Unity 6.1+
- Unity OpenXR Plugin 1.15.1
- Unity Input System 1.14.2
- XR Plug-in Management 4.5.0
- Android ARM64 / IL2CPP

As versões de pacotes são declaradas no manifesto do projeto. A configuração do runtime OpenXR deve ser validada no Editor, seguindo a documentação da Meta.

## Validação

O workflow do GitHub executa verificações estáticas dos arquivos e do manifesto. Isso não substitui a compilação C#, a geração do APK ou testes no hardware real.
