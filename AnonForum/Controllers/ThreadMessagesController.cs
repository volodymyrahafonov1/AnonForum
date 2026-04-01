using AnonForum.Data.Context;
using AnonForum.Data.DataClass;
using AnonForum.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnonForum.Controllers
{
    public class ThreadMessagesController : Controller
    {
        private readonly BoardContext _boardContext;
        private readonly MessageContext _messageContext;
        private readonly ThreadContext _threadContext;

        public ThreadMessagesController(BoardContext boardContext, MessageContext messageContext, ThreadContext threadContext)
        {
            _boardContext = boardContext;
            _messageContext = messageContext;
            _threadContext = threadContext;
        }

        public async Task<IActionResult> Index(int? id)
        {
            var boards = await _boardContext.Boards.ToListAsync();
            var selectedThread = await _threadContext.ThreadsMessages.Where(t => t.Id == id).ToListAsync();
            var messages = await _messageContext.Messages.Where(m => m.ThreadOnId == selectedThread.First().Id).ToListAsync();

            ThreadMessageModel m = new ThreadMessageModel { boards = boards, thread = selectedThread.First(), messages = messages };

            return View(m);
        }

        [HttpPost]
        public async Task<IActionResult> AddMessage(int? id, string? MessageText = "")
        {
            if (ModelState.IsValid && id != null && MessageText != null && MessageText != "" && MessageText.Length < 1000)
            {
                Message newMessage = new Message { MessageText = MessageText, createdOn=DateTime.Now, ThreadOnId=(int)id };
                _messageContext.Add(newMessage);
                await _messageContext.SaveChangesAsync();
            }

            if (id == null) id = 0;

            return RedirectToAction("Index", new { id = id });
        }
    }
}
