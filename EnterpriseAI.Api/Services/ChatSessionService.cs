using EnterpriseAI.Api.Data;
using EnterpriseAI.Api.DTOs;
using EnterpriseAI.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseAI.Api.Services
{
    public class ChatSessionService : IChatSessionService
    {
        private readonly ApplicationDbContext _dbContext;

        public ChatSessionService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ChatSessionResponse> CreateSessionAsync(
            string title,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var session = new ChatSession
            {
                Id = Guid.NewGuid(),
                Title = title,
                CreatedAt = now,
                UpdatedAt = now
            };

            _dbContext.ChatSessions.Add(session);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ChatSessionResponse(
                session.Id,
                session.Title,
                session.CreatedAt,
                session.UpdatedAt,
                Array.Empty<ChatMessageResponse>()
            );
        }

        public async Task<IReadOnlyList<ChatSessionSummaryResponse>>
            GetAllSessionsAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.ChatSessions
                .AsNoTracking()
                .OrderByDescending(session => session.UpdatedAt)
                .Select(session => new ChatSessionSummaryResponse(
                    session.Id,
                    session.Title,
                    session.CreatedAt,
                    session.UpdatedAt,
                    session.Messages.Count
                ))
                .ToListAsync(cancellationToken);
        }

        public async Task<ChatSessionResponse?> GetSessionByIdAsync(
            Guid sessionId,
            CancellationToken cancellationToken)
        {
            var session = await _dbContext.ChatSessions
                .AsNoTracking()
                .Include(session => session.Messages)
                .FirstOrDefaultAsync(
                    session => session.Id == sessionId,
                    cancellationToken);

            if (session is null)
            {
                return null;
            }

            var messages = session.Messages
                .OrderBy(message => message.CreatedAt)
                .Select(message => new ChatMessageResponse(
                    message.Id,
                    message.Role,
                    message.Content,
                    message.CreatedAt
                ))
                .ToList();

            return new ChatSessionResponse(
                session.Id,
                session.Title,
                session.CreatedAt,
                session.UpdatedAt,
                messages
            );
        }

        public async Task<ChatMessageResponse?> AddUserMessageAsync(
            Guid sessionId,
            string content,
            CancellationToken cancellationToken)
        {
            var session = await _dbContext.ChatSessions
                .FirstOrDefaultAsync(
                    session => session.Id == sessionId,
                    cancellationToken);

            if (session is null)
            {
                return null;
            }

            var message = new ChatMessage
            {
                Id = Guid.NewGuid(),
                ChatSessionId = sessionId,
                Role = "user",
                Content = content,
                CreatedAt = DateTime.UtcNow
            };

            session.Messages.Add(message);
            session.UpdatedAt = message.CreatedAt;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ChatMessageResponse(
                message.Id,
                message.Role,
                message.Content,
                message.CreatedAt
            );
        }

        public async Task<bool> DeleteSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken)
        {
            var session = await _dbContext.ChatSessions
                .FirstOrDefaultAsync(
                    session => session.Id == sessionId,
                    cancellationToken);

            if (session is null)
            {
                return false;
            }

            _dbContext.ChatSessions.Remove(session);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}