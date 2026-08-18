using System;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace EmailSender
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Відправка Email з вкладенням ===");

            Console.Write("Введіть вашу Gmail адресу: ");
            string fromAddress = Console.ReadLine();

            Console.Write("Введіть App Password: ");
            string appPassword = Console.ReadLine();

            Console.Write("Введіть адресу отримувача: ");
            string toAddress = Console.ReadLine();

            Console.Write("Тема листа: ");
            string subject = Console.ReadLine();

            Console.Write("Текст листа: ");
            string body = Console.ReadLine();

            Console.Write("Введіть шлях до файлу для вкладення (залиште порожнім, якщо без вкладення): ");
            string attachmentPath = Console.ReadLine();

            try
            {
                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(fromAddress);
                    mail.To.Add(toAddress);
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    if (!string.IsNullOrWhiteSpace(attachmentPath) && File.Exists(attachmentPath))
                    {
                        Attachment attachment = new Attachment(attachmentPath);
                        mail.Attachments.Add(attachment);
                    }
                    else if (!string.IsNullOrWhiteSpace(attachmentPath))
                    {
                        Console.WriteLine("Файл не знайдено! Відправка без вкладення.");
                    }

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(fromAddress, appPassword);
                        smtp.EnableSsl = true;

                        Console.WriteLine("Відправка листа...");
                        smtp.Send(mail);
                        Console.WriteLine("Лист успішно відправлено!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при відправці листа: {ex.Message}");
            }
        }
    }
}
