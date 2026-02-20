// See https://aka.ms/new-console-template for more information
using Builder_Report;

var director = new ReportDirector();
var builder = new PdfReportBuilder();
var report = director.BuildCompleteReport(builder);


var reportFluente = new FluentReportBuilder()
.WithTitle("Relatório Fluente")
.WithHeader()
.WithFooter()
.Build();