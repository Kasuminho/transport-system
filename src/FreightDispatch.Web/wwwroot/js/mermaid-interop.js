import mermaid from 'https://esm.sh/mermaid@11/dist/mermaid.esm.min.mjs';
mermaid.initialize({ startOnLoad: false, theme: 'base' });

window.renderMermaidDiagram = async (elementId, diagramSource) => {
    const { svg } = await mermaid.render('mermaid-svg-' + elementId, diagramSource);
    document.getElementById(elementId).innerHTML = svg;
};
