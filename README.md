# Seletor de Personagens — Semana do Zero ao Programador Contratado

Página interativa de seleção de personagem, desenvolvida em **HTML, CSS e JavaScript puro**, como parte do desafio "Semana do Zero ao Programador Contratado".

> Nota: apesar do nome do repositório ("Dragonball"), o tema visual do projeto é uma ambientação cyberpunk/sci-fi com 5 personagens hackers/programadores fictícios (Cyberstorm, CodePixie, HexBlade, NeonPulse e Codebreaker) — não personagens de Dragon Ball.

## Tecnologias

- HTML5 semântico
- CSS3 (com separação entre `reset.css`, `estilos.css` e `responsivo.css` para responsividade)
- JavaScript (manipulação de DOM, sem frameworks)

## Funcionalidades

- Exibição de 5 personagens, cada um com imagem, nome e descrição
- Troca de personagem selecionado ao clicar nos ícones/botões inferiores
- Layout responsivo, com imagens diferentes para desktop e mobile (`picture` + `srcset`)

## Como funciona

O JavaScript escuta o clique em cada botão de ícone e:
1. Remove a classe `selecionado` do botão e do personagem atualmente ativos
2. Adiciona a classe `selecionado` ao botão clicado e ao personagem correspondente (pelo índice na lista)
3. O CSS usa essa classe para controlar qual personagem aparece em tela

## Estrutura do projeto

```
├── index.html
└── src/
    ├── css/
    │   ├── reset.css
    │   ├── estilos.css
    │   └── responsivo.css
    ├── js/
    │   └── index.js
    └── imagens/
```

## Como executar

Não requer instalação nem build — é só abrir o `index.html` no navegador, ou usar a extensão "Live Server" do VS Code para recarregamento automático.

## O que aprendi com esse projeto

- Manipulação de DOM com JavaScript puro (seleção de elementos, `addEventListener`, `classList`).
- Uso de `<picture>` e `srcset` para servir imagens diferentes conforme o tamanho de tela.
- Organização de CSS em arquivos separados por responsabilidade (reset, estilos base, responsividade).
