<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    version="2.0" 
    exclude-result-prefixes="yes">
<xsl:template match="/partidas">
    <html>
        <head>
            <title>Consultas XPath</title>
        </head>
        <body>
            <h1>Consultas</h1>
            <div id="Xpath">
               <xsl:value-of select="/"/>
               Nodo actual: <xsl:value-of select="name()"/>
               Nodo relativo: <xsl:value-of select="/partidas/p:partida/nombre"/>
               Recorriendo nodos <xsl:for-each select="/partidas/p:partida/nombre"/>
               Devolviendo un nodo con independencia de su jerarquia: <xsl:for-each select="//texto/fecha"/>
               Devolviendo un nodo subiendo desde el nodo padre: <xsl:for-each select="../texto/fecha"/>
               Devolviendo los atributos de un nodo: <xsl:for-each select="//texto/fecha/@format"/>
               Devolviendo solo el contenido de un nodo: <xsl:for-each select="/partidas[1]"/>
               Devolviendo elementos con condicion <xsl:for-each select="/partidas[cara = 'c']"/>
               Devolviendo elementos con condicion <xsl:for-each select="/partidas[folio&gt;12]"/>  
               Devolviendo elementos con condicion <xsl:for-each select="/partidas[folio&gt;12]/nombre"/>
               
               <!--se mete entre corchetes el nodo y su condicion-->
            </div>
        </body>
    </html>
</xsl:template>
</xsl:stylesheet>