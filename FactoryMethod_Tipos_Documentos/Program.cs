// See https://aka.ms/new-console-template for more information
using FactoryMethod_Criador_De_Documentos;
using FactoryMethod_Tipos_Documentos;

CriadorDocumento criadorPDF = new CriadorPdf();
criadorPDF.GerarDocumento();


CriadorDocumento criadorWord = new CriadorWord();
criadorWord.GerarDocumento();


CriadorDocumento criadorTxt = new CriadorTxt();
criadorTxt.GerarDocumento();