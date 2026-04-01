using AnonForum.Data.Context;
using Azure.Messaging;
using AnonForum.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnonForum.Data.DataClass;

namespace AnonForum.Controllers
{
    public class BoardController : Controller
    {
        private readonly BoardContext _boardContext;
        private readonly ThreadContext _threadContext;

        public BoardController(BoardContext boardContext, ThreadContext threadContext ) { 
            _boardContext = boardContext;   
            _threadContext = threadContext; 
        }

        public async Task<IActionResult> Index(string? b)
        {
            var boards = await _boardContext.Boards.ToListAsync();
            var selectedBoard = await _boardContext.Boards.Where(board => board.BoardSymbols == b).ToListAsync();
            var threads = await _threadContext.ThreadsMessages.Where(t => t.BoardOnId == selectedBoard.First().Id).ToListAsync();

            BoardModel m = new BoardModel { boards=boards, selectedBoard=selectedBoard.First(), threads=threads };

            return View(m);
        }

        [HttpPost]
        public async Task<IActionResult> CreateThread(int? id, string? ThreadDescriptionCreate="", string? ThreadNameCreate = "") {
            if (ModelState.IsValid && id != null && ThreadNameCreate != null && ThreadDescriptionCreate != null && ThreadDescriptionCreate!="" && ThreadNameCreate != "" && ThreadDescriptionCreate.Length < 500 && ThreadNameCreate.Length < 40) {
                ThreadMessages newThread = new ThreadMessages { Description=ThreadDescriptionCreate, 
                    Name= ThreadNameCreate, CreatedOn=DateTime.Now, BoardOnId=(int)id };
                _threadContext.Add(newThread);
                await _threadContext.SaveChangesAsync();
            }

            if (id == null) id = 0;

            var selectedBoard = await _boardContext.Boards.Where(board => board.Id == id).ToListAsync();

            return RedirectToAction("Index", new { b = selectedBoard.First().BoardSymbols });
        }
    }
}
