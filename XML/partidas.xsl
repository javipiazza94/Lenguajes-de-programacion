<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    version="2.0" 
    exclude-result-prefixes="yes">
    <!-- El prefijo xsl tiene unas etiquetas predefinidas para iniciar la transformacion del documento. La inicial es template-->
<xsl:template match="partidas"> <!-- El atributo match pertenece al punto donde efectuaremos la transformacion. Es obligatorio-->
    <html>
        <head>
            <title>Partidas de bautismo</title>
        </head>
        <body>
            <div id="Principal">
                <h1>Encabezado</h1>
                <xsl:for-each select="p:partidas">
                    <div id="tabla partidas">
                        <table>
                            <xsl:value-of select= "partidas"/>
                            <tr>
                                <th>
                                    <ul>
                                        <li>Folio <xsl:value-of select= "p:partida/folio"/></li>
                                        <li>Cara <xsl:value-of select= "p:partida/cara"/></li>
                                        <li>id <xsl:value-of select= "p:partida/id"/></li>
                                    </ul>
                                </th>
                                <th colspan="2">
                                    <b>nombre<xsl:value-of select= "p:partida/nombre"/></b>
                                </th>

                            </tr>
                            <tr>
                                <td class = "texto" colspan="3">
                                        <xsl:value-of select= "p:partida/texto"/>
                                </td>
                            
                            </tr>
                            <tr>
                                <td class = "firma">
                                    <xsl:value-of select= "p:partida/firma"/>
                                </td>
                                <td class = "enlace">
                                    <a href="partidas.xml" target="_blank">Ver XML </a>
                                </td>
                                <td class ="email">
                                    <a href="mailto:contacto@gmail.com"><p>Contactame</p></a>
                                </td>
                            </tr>
                        </table>
                    </div>
                </xsl:for-each>
            </div>
        </body>
    </html>
</xsl:template>
</xsl:stylesheet>