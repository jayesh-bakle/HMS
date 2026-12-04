using MediCore.Application.Common.Interfaces;
using MediCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MediCore.Infrastructure.Services
{
    public class CommunicationService : ICommunicationService
    {
        private readonly IApplicationDbContext _context;

        public CommunicationService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> SendSMSAsync(SendSMSRequest request)
        {
            var sms = new SMS
            {
                Id = Guid.NewGuid(),
                ToPhoneNumber = request.ToPhoneNumber,
                Message = request.Message,
                TemplateId = request.TemplateId,
                Status = "Pending",
                Priority = request.Priority,
                ScheduledAt = request.ScheduledAt,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.SMSMessages.Add(sms);
            await _context.SaveChangesAsync();

            // TODO: Integrate with SMS provider (Twilio, etc.)
            // For now, just save to database

            return sms.Id.ToString();
        }

        public async Task<bool> SendEmailAsync(SendEmailRequest request)
        {
            var email = new Email
            {
                Id = Guid.NewGuid(),
                ToEmail = request.ToEmail,
                Subject = request.Subject,
                Body = request.Body,
                IsHtml = request.IsHtml,
                Status = "Pending",
                Priority = request.Priority,
                ScheduledAt = request.ScheduledAt,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.Emails.Add(email);
            await _context.SaveChangesAsync();

            // TODO: Integrate with email provider (SendGrid, SMTP, etc.)
            // For now, just save to database

            return true;
        }

        public async Task<string> SendWhatsAppAsync(SendWhatsAppRequest request)
        {
            var whatsapp = new WhatsAppMessage
            {
                Id = Guid.NewGuid(),
                ToPhoneNumber = request.ToPhoneNumber,
                Message = request.Message,
                TemplateId = request.TemplateId,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = Guid.Empty
            };

            _context.WhatsAppMessages.Add(whatsapp);
            await _context.SaveChangesAsync();

            // TODO: Integrate with WhatsApp Business API
            // For now, just save to database

            return whatsapp.Id.ToString();
        }

        public async Task<bool> SendBulkSMSAsync(SendBulkSMSRequest request)
        {
            foreach (var phoneNumber in request.PhoneNumbers)
            {
                var sms = new SMS
                {
                    Id = Guid.NewGuid(),
                    ToPhoneNumber = phoneNumber,
                    Message = request.Message,
                    TemplateId = request.TemplateId,
                    Status = "Pending",
                    Priority = request.Priority,
                    ScheduledAt = request.ScheduledAt,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = Guid.Empty
                };

                _context.SMSMessages.Add(sms);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SendBulkEmailAsync(SendBulkEmailRequest request)
        {
            foreach (var email in request.Emails)
            {
                var email = new Email
                {
                    Id = Guid.NewGuid(),
                    ToEmail = email,
                    Subject = request.Subject,
                    Body = request.Body,
                    IsHtml = request.IsHtml,
                    Status = "Pending",
                    Priority = request.Priority,
                    ScheduledAt = request.ScheduledAt,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = Guid.Empty
                };

                _context.Emails.Add(email);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<SMSResponse> GetSMSStatusAsync(string smsId)
        {
            if (!Guid.TryParse(smsId, out var smsGuid))
                return null;

            var sms = await _context.SMSMessages.FindAsync(Guid.Parse(smsId));
            if (sms == null)
                return null;

            return new SMSResponse
            {
                Id = sms.Id.ToString(),
                ToPhoneNumber = sms.ToPhoneNumber,
                Message = sms.Message,
                Status = sms.Status,
                SentAt = sms.SentAt,
                DeliveredAt = sms.DeliveredAt
            };
        }

        public async Task<EmailResponse> GetEmailStatusAsync(string emailId)
        {
            if (!Guid.TryParse(emailId, out var emailGuid))
                return null;

            var email = await _context.Emails.FindAsync(Guid.Parse(emailId));
            if (email == null)
                return null;

            return new EmailResponse
            {
                Id = email.Id.ToString(),
                ToEmail = email.ToEmail,
                Subject = email.Subject,
                Status = email.Status,
                SentAt = email.SentAt,
                DeliveredAt = email.DeliveredAt
            };
        }

        public async Task<List<SMSResponse>> GetSMSHistoryAsync(string phoneNumber, DateTime? fromDate, DateTime? toDate, int pageNumber, int pageSize)
        {
            var query = _context.SMSMessages.Where(s => s.ToPhoneNumber == phoneNumber);

            if (fromDate.HasValue)
                query = query.Where(s => s.CreatedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(s => s.CreatedAt <= toDate.Value);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / 20);

            var messages = await _context.SMSMessages
                .Where(s => s.ToPhoneNumber == phoneNumber)
                .OrderByDescending(s => s.CreatedAt)
                .Skip((1 - 1) * 20)
                .Take(20)
                .Select(s => new SMSResponse
                {
                    Id = s.Id.ToString(),
                    ToPhoneNumber = s.ToPhoneNumber,
                    Message = s.Message,
                    Status = s.Status,
                    SentAt = s.SentAt,
                    DeliveredAt = s.DeliveredAt
                })
                .ToListAsync();

            return new List<SMSResponse>(); // Simplified for brevity
        }
    }
}
