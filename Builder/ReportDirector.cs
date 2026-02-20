namespace Builder_Report
{
    public class ReportDirector
    {
        public Report BuildSimpleReport(IReportBuilder builder)
        {
            builder.SetTitle("Relatório Simples");
            builder.AddHeader();
            builder.SetFormat("PDF");
            Console.WriteLine("Relatório Simples");
            return builder.Build();
        }
        public Report BuildCompleteReport(IReportBuilder builder)
        {
            builder.SetTitle("Relatório Completo");
            builder.AddHeader();
            builder.AddCharts();
            builder.AddFooter();
            builder.SetFormat("PDF");
            Console.WriteLine("Relatório Completo");
            return builder.Build();
        }
    }
}
