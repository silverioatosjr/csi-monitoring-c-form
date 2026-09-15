using CSIEmployeeMonitoringSystem.Models;
using CSIEmployeeMonitoringSystem.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIEmployeeMonitoringSystem.Services
{
    class PrintService
    {
        public PrintService()
        {
            sfC = new StringFormat();
            sfC.Alignment = StringAlignment.Center;
            sfR = new StringFormat();
            sfR.Alignment = StringAlignment.Far;
            sfL = new StringFormat();
            sfL.Alignment = StringAlignment.Near;
            height = 18;
            rowDefaultHeight = 15;
            leftMargin = 48;
            topMargin = 48;
            dtrRowDefaultHeight = 12;
            dtrHeight = 15;
        }
        private StringFormat sfC;
        private StringFormat sfR;
        private StringFormat sfL;
        private int height;
        private int rowDefaultHeight;
        private int dtrRowDefaultHeight;
        private int dtrHeight;
        private int leftMargin;
        private int topMargin;
        public void PrintSchedules(PrintPageEventArgs e, DataGridView dgv)
        {
            // 72 points = 1 inch
            //9 points = 1/8 inch
            //72/2 = 36
            DrawBoldString(e, "TIME", leftMargin, topMargin, 96, height, sfL);
            DrawBoldString(e, "SUBJECT", leftMargin + 96, topMargin, 240, height, sfL);
            DrawBoldString(e, "RM", leftMargin + 336, topMargin, 96, height, sfL);
            DrawBoldString(e, "DAY", leftMargin + 432, topMargin, 48, height, sfL);
            DrawBoldString(e, "INSTRUCTOR", leftMargin + 480, topMargin, 192, height, sfL);
            DrawBoldString(e, "COURSE", leftMargin + 672, topMargin, 144, height, sfL);
            int rowHeight = rowDefaultHeight;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                DrawString(e, $"{row.Cells[6].Value.ToString()}-{row.Cells[7].Value.ToString()}", leftMargin, topMargin+rowHeight, 96, height, sfL);
                DrawString(e, $"({row.Cells[3].Value.ToString()}) {row.Cells[4].Value.ToString()}", leftMargin + 96, topMargin + rowHeight, 240, height, sfL);
                DrawString(e, $"{row.Cells[9].Value.ToString()}", leftMargin + 336, topMargin + rowHeight, 96, height, sfL);
                DrawString(e, $"{row.Cells[8].Value.ToString().Substring(0,3)}", leftMargin + 432, topMargin + rowHeight, 48, height, sfL);
                DrawString(e, $"{row.Cells[2].Value.ToString()}", leftMargin + 480, topMargin + rowHeight, 192, height, sfL);
                DrawString(e, row.Cells[5].Value!=null? row.Cells[5].Value.ToString():"", leftMargin + 672, topMargin + rowHeight, 144, height, sfL);
                rowHeight += rowDefaultHeight;
            }

        }

        public void PrintDtrs(PrintPageEventArgs e, DataGridView dgv, string name, string cutoff)
        {
            // 72 points = 1 inch
            //9 points = 1/8 inch
            //72/2 = 36
            int rowHeight = rowDefaultHeight;
            leftMargin = leftMargin - 15;
            DrawBoldString(e, "COMPUTER SYSTEMS INSTITUTE", 0, topMargin, 816, height, sfC);
            DrawBoldString(e, "F. Imperial St., Kapantawan, Legazpi City", 0, topMargin + rowHeight, 816, 22, sfC);
            rowHeight += 22;
            DrawBoldString(e, "D T R", 0, topMargin + rowHeight, 816, height, sfC);
            rowHeight += 22;
            DrawBoldString(e, $"Cut-Off: {cutoff}", 0, topMargin + rowHeight, 816, height, sfC);
            rowHeight += 32;
            DrawBoldString(e, $"EMPLOYEE:     {name}", leftMargin, topMargin + rowHeight, 288, height, sfL);
            rowHeight += 28;
            DrawBoldString(e, "TIME", leftMargin, topMargin + rowHeight, 120, height, sfL);
            DrawBoldString(e, "SUBJECT", leftMargin + 120, topMargin + rowHeight,288, height, sfL);
            DrawBoldString(e, "TIME IN", leftMargin + 408, topMargin + rowHeight, 85, height, sfL);
            DrawBoldString(e, "TIME OUT", leftMargin + 493, topMargin + rowHeight, 85, height, sfL);
            DrawBoldString(e, "RNDRD", leftMargin + 578, topMargin + rowHeight, 85, height, sfL);
            DrawBoldString(e, "DATE", leftMargin + 663, topMargin + rowHeight, 96, height, sfL);
            rowHeight += rowDefaultHeight+7;
            float totalHours = 0;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                DrawString(e, row.Cells[1].Value?.ToString(), leftMargin, topMargin + rowHeight, 120, height, sfL);
                DrawString(e, row.Cells[2].Value?.ToString(), leftMargin + 120, topMargin + rowHeight, 288, height, sfL);
                DrawString(e, row.Cells[3].Value?.ToString(), leftMargin + 408, topMargin + rowHeight, 85, height, sfL);
                DrawString(e, row.Cells[4].Value?.ToString(), leftMargin + 493, topMargin + rowHeight, 85, height, sfL);
                DrawString(e, row.Cells[5].Value?.ToString(), leftMargin + 578, topMargin + rowHeight, 85, height, sfL);
                DrawString(e, row.Cells[7].Value?.ToString(), leftMargin + 663, topMargin + rowHeight, 96, height, sfL);
                rowHeight += rowDefaultHeight;
                totalHours += float.Parse(row.Cells[8].Value.ToString());
            }
            
            rowHeight += rowDefaultHeight;

            double hoursRendered = 0.0;
            if (totalHours > 0)
            {
                string[] rendered = totalHours.ToString("0.00").Split('.');
                int hr = int.Parse(rendered[0]);
                double minRendered = 0.0;
                if (int.Parse(rendered[1]) > 0)
                {
                    double min = double.Parse($"0.{rendered[1]}");
                    double convert = (60.0 / 100.0);
                    minRendered = min * convert;
                }
                hoursRendered = hr + minRendered;
            }

            DrawBoldString(e, $"TOTAL HOURS: {hoursRendered.ToString("0.00").Replace(".", ":")}", leftMargin, topMargin + rowHeight, 288, height, sfL);
            rowHeight += rowDefaultHeight;
            //DrawBoldString(e, $"DECIMAL VALUE: {totalHours.ToString("0.00")}", leftMargin, topMargin + rowHeight, 288, height, sfL);
        }

        public void PrintPayroll(PrintPageEventArgs e, PayrollData payroll)
        {
            // 72 points = 1 inch
            //9 points = 1/8 inch
            //72/2 = 36
            int rowHeight = rowDefaultHeight;
            DrawBoldString(e, "COMPUTER SYSTEMS INSTITUTE", 0, topMargin, 816, height, sfC);
            DrawBoldString(e, "F. Imperial St., Kapantawan", 0, topMargin+rowHeight, 816, 22, sfC);
            rowHeight += rowDefaultHeight;
            DrawBoldString(e, "Legazpi City", 0, topMargin + rowHeight, 816, height, sfC);
            rowHeight += 35;
            DrawBoldString(e, "P A Y S L I P", 0, topMargin + rowHeight, 816, height, sfC);
            rowHeight += 48;
            DrawString(e, $"Name:", leftMargin, topMargin + rowHeight, 52, height, sfL);
            DrawBoldString(e, $"{payroll.employee.lastName}, {payroll.employee.firstName}", leftMargin+52, topMargin + rowHeight, 300, height, sfL);
            DrawString(e, $"Monthly Rate:", leftMargin+380, topMargin + rowHeight, 130, height, sfL);
            DrawBoldString(e, FormattNumber(payroll.employee.basicSalary), leftMargin + 530, topMargin + rowHeight, 200, dtrHeight, sfR);
            rowHeight += 22;
            DrawString(e, $"Days Worked:", leftMargin, topMargin + rowHeight, 230, height, sfL);
            DrawBoldString(e, (payroll.employee.designation== "Other")?payroll.daysWorked.ToString():"", leftMargin + 52, topMargin + rowHeight, 200, dtrHeight, sfL);
            DrawString(e, $"Semi-Monthly Rate:", leftMargin + 380, topMargin + rowHeight, 210, height, sfL);
            DrawBoldString(e, FormattNumber((payroll.employee.basicSalary / 2)), leftMargin + 590, topMargin + rowHeight, 140, dtrHeight, sfR);
            rowHeight += 22;
            DrawString(e, $"Cut-off:", leftMargin, topMargin + rowHeight, 230, height, sfL);
            DrawBoldString(e, payroll.cutOff, leftMargin + 52, topMargin + rowHeight, 200, dtrHeight, sfL);
            DrawString(e, $"Hourly Rate:", leftMargin + 380, topMargin + rowHeight, 130, height, sfL);
            DrawBoldString(e, FormattNumber(payroll.employee.hourlyRate), leftMargin + 530, topMargin + rowHeight, 200, dtrHeight, sfR);
            rowHeight += 32;
            DrawHeaderString(e, $"DTR", leftMargin, topMargin + rowHeight, 350, height, sfC);
            //Deductions
            DrawHeaderString(e, "DEDUCTIONS", leftMargin+380, topMargin + rowHeight, 350, height, sfC);
            int deduction = rowHeight + 42;
            DrawPayrollString(e, "SSS", leftMargin + 380, topMargin + deduction, 130, dtrHeight, sfL);
            DrawPayrollString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.sss), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 22;
            DrawPayrollString(e, "PAGIBIG", leftMargin + 380, topMargin + deduction, 130, dtrHeight, sfL);
            DrawPayrollString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.pagibig), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 22;
            DrawPayrollString(e, "PHILHEALTH", leftMargin + 380, topMargin + deduction, 130, dtrHeight, sfL);
            DrawPayrollString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.philhealth), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 22;
            DrawPayrollString(e, "TAX", leftMargin + 380, topMargin + deduction, 150, dtrHeight, sfL);
            DrawPayrollString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.tax), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 100;
            DrawHeaderString(e, "TOTAL", leftMargin + 380, topMargin + deduction, 350, height, sfC);
            deduction += 42;
            DrawPayrollBoldString(e, "ALLOW/ADJ", leftMargin + 380, topMargin + deduction, 150, dtrHeight, sfL);
            DrawPayrollBoldString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.allowance), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 22;
            DrawPayrollBoldString(e, "GROSS PAY", leftMargin + 380, topMargin + deduction, 150, dtrHeight, sfL);
            DrawPayrollBoldString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.grossPay), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 22;
            DrawPayrollBoldString(e, "TOTAL DEDUCTIONS", leftMargin + 380, topMargin + deduction, 150, dtrHeight, sfL);
            DrawPayrollBoldString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.sss+payroll.tax+payroll.pagibig+payroll.philhealth), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 22;
            DrawPayrollBoldString(e, "NET PAY", leftMargin + 380, topMargin + deduction, 150, dtrHeight, sfL);
            DrawPayrollBoldString(e, ":", leftMargin + 510, topMargin + deduction, 20, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(payroll.netPay), leftMargin + 530, topMargin + deduction, 200, dtrHeight, sfR);
            deduction += 42;
            DrawSalaryString(e, "SALARY: " + FormattNumber(payroll.netPay+payroll.allowance), leftMargin + 380, topMargin + deduction, 350, height, sfC);

            rowHeight += 24;
            DrawPayrollBoldString(e, "TIME IN", leftMargin, topMargin + rowHeight, 70, dtrHeight, sfL);
            DrawPayrollBoldString(e, "TIME OUT", leftMargin + 70, topMargin + rowHeight, 70, dtrHeight, sfL);
            DrawPayrollBoldString(e, "RENDERED", leftMargin + 140, topMargin + rowHeight, 80, dtrHeight, sfL);
            DrawPayrollBoldString(e, "DAY", leftMargin + 220, topMargin + rowHeight, 50, dtrHeight, sfL);
            DrawPayrollBoldString(e, "DATE", leftMargin + 270, topMargin + rowHeight, 70, dtrHeight, sfL);
            rowHeight += 18;
            float totalHours = 0;
            foreach (var dtr in payroll.dtrs)
            {
                totalHours = totalHours + dtr.hoursRendered;
                DrawPayrollString(e, dtr.timeIn.ToString(), leftMargin, topMargin + rowHeight, 70, dtrHeight, sfL);
                DrawPayrollString(e, dtr.timeOut.ToString(), leftMargin + 70, topMargin + rowHeight, 70, dtrHeight, sfL);
                DrawPayrollString(e, FormattNumber(dtr.hoursRendered), leftMargin + 140, topMargin + rowHeight, 80, dtrHeight, sfL);
                DrawPayrollString(e, dtr.day.Substring(0,3), leftMargin + 220, topMargin + rowHeight, 50, dtrHeight, sfL);
                DrawPayrollString(e, dtr.date.ToString(), leftMargin + 270, topMargin + rowHeight, 65, dtrHeight, sfL);
                rowHeight += dtrRowDefaultHeight;
            }
            rowHeight += dtrRowDefaultHeight;
            DrawPayrollBoldString(e, "TOTAL HRS:", leftMargin, topMargin + rowHeight, 75, dtrHeight, sfL);
            DrawPayrollBoldString(e, FormattNumber(totalHours), leftMargin+140, topMargin + rowHeight, 70, dtrHeight, sfL);
        }

        private void DrawSalaryString(PrintPageEventArgs e, string content, float x, float y, float width, float height, StringFormat sF)
        {
            e.Graphics.DrawRectangle(new Pen(Brushes.Black, 2), x, y, width,40);
            e.Graphics.DrawString(content, new Font("Arial", 12, FontStyle.Bold), Brushes.Black, new RectangleF(x, y + 12, width, height), sF);
        }
        private void DrawHeaderString(PrintPageEventArgs e, string content, float x, float y, float width, float height, StringFormat sF)
        {
            e.Graphics.FillRectangle(Brushes.LightGray, x, y, width, height+4);
            e.Graphics.DrawString(content, new Font("Arial", 9, FontStyle.Bold), Brushes.Black, new RectangleF(x, y+5, width, height), sF);
        }
        private void DrawString(PrintPageEventArgs e, string content, float x, float y, float width, float height, StringFormat sF)
        {
            e.Graphics.DrawString(content, new Font("Arial", 9, FontStyle.Regular), Brushes.Black, new RectangleF(x, y, width, height), sF);
        }
        private void DrawBoldString(PrintPageEventArgs e, string content, float x, float y, float width, float height, StringFormat sF)
        {
            e.Graphics.DrawString(content, new Font("Arial", 10, FontStyle.Bold), Brushes.Black, new RectangleF(x, y, width, height), sF);
        }

        private void DrawPayrollBoldString(PrintPageEventArgs e, string content, float x, float y, float width, float height, StringFormat sF)
        {
            e.Graphics.DrawString(content, new Font("Arial", 8, FontStyle.Bold), Brushes.Black, new RectangleF(x, y, width, height), sF);
        }

        private void DrawPayrollString(PrintPageEventArgs e, string content, float x, float y, float width, float height, StringFormat sF)
        {
            e.Graphics.DrawString(content, new Font("Arial", 8, FontStyle.Regular), Brushes.Black, new RectangleF(x, y, width, height), sF);
        }

        private string FormattNumber(float amount)
        {
            string output = "0";
            if(amount >= 1000)
            {
                output = amount.ToString("0,000.00");
            } else
            {
                output = amount.ToString("0.00");
            }

            return output;
        }
    }
}
