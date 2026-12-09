using Krznaric_AADBDT.Data;
using Krznaric_AADBDT.Models;
using System;

namespace Krznaric_AADBDT.Patterns.Observer
{
    public class LoggerObserver : IActionObserver
    {
        private readonly AppDbContext _context;

        public LoggerObserver(AppDbContext context)
        {
            _context = context;
        }

        public void Update(string? userId, string operation)
        {
            var actionLog = new ActionLog
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                Operation = operation
            };

            _context.ActionLogs.Add(actionLog);
            _context.SaveChanges();
        }
    }
}