using CommunityToolkit.Mvvm.ComponentModel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MediCore.Desktop.Reports
{
    public partial class ReportViewModel : ObservableObject
    {
        public ObservableCollection<ReportData> Reports { get; set; }
        public ICommand GenerateReportCommand { get; }
        public ICommand ExportPdfCommand { get; }

        public ReportViewModel()
        {
            Reports = new ObservableCollection<ReportData>();
            GenerateReportCommand = RelayCommand.ExecuteAsync(OnGenerateReport);
            ExportPdfCommand = RelayCommand(OnExportPdf);
        }

        private async Task OnGenerateReport()
        {
            // Generate sample report data
            Reports.Clear();
            
            for (int i = 0; i < 10; i++)
            {
                Reports.Add(new ReportData
                {
                    PatientName = $"Patient {i + 1}",
                    VisitDate = DateTime.Now.AddDays(-i),
                    Diagnosis = $"Sample diagnosis {i + 1}",
                    Doctor = $"Dr. {new string((char)('A' + i), 1)}",
                    Department = new string(new char[] { (char)('L' + i), (char)('A' + i), (char)('B' + i) }),
                    BillAmount = (i + 1) * 100m
                });
            }
        }

        private void OnExportPdf()
        {
            if (Reports.Count == 0) return;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSize.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Background(Colors.White);
                    page.Content().Padding(1, Unit.Centimetre).Content(
                        header => 
                        {
                            header.Row(row =>
                            {
                                row.Cell().Column(() =>
                                {
                                    paragraph => 
                                    {
                                        Text("MediCore HMS - Report");
                                        FontSize(20);
                                        Bold();
                                    };
                                });
                                row.Cell().Column(() =>
                                {
                                    paragraph => 
                                    {
                                        Text(DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                                        FontSize(12);
                                        Italic();
                                    };
                                });
                            });
                        });
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            column.RelativeSize(15);
                            column.RelativeSize(20);
                            column.RelativeSize(20);
                            column.RelativeSize(15);
                            column.RelativeSize(15);
                            column.RelativeSize(15);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background(Colors.Grey.Lighten2).Column("Patient");
                            header.Cell().Background(Colors.Grey.Lighten2).Column("Date");
                            header.Cell().Background(Colors.Grey.Lighten2).Column("Diagnosis");
                            header.Cell().Background(Colors.Grey.Lighten2).Column("Doctor");
                            header.Cell().Background(Colors.Grey.Lighten2).Column("Dept");
                            header.Cell().Background(Colors.Grey.Lighten2).Column("Amount");
                        });

                        foreach (var report in Reports.Take(10))
                        {
                            table.Row(row =>
                            {
                                row.Cell().Text(report.PatientName);
                                row.Cell().Text(report.VisitDate.ToShortDateString());
                                row.Cell().Text(report.Diagnosis);
                                row.Cell().Text(report.Doctor);
                                row.Cell().Text(report.Department);
                                row.Cell().Text(report.BillAmount.ToString("C"));
                            });
                        }
                    });
                });
            });

            // Save PDF
            var filePath = $"Reports__{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            document.GenerateFile(filePath);
            System.Windows.MessageBox.Show($"Report exported to {filePath}");
        }
    }

    public partial class ReportData
    {
        public string PatientName { get; set; }
        public DateTime VisitDate { get; set; }
        public string Diagnosis { get; set; }
        public string Doctor { get; set; }
        public string Department { get; set; }
        public decimal BillAmount { get; set; }
    }
}
