using api.Dtos.Comment;
using api.Interfaces;
using api.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[Route("api/comment")]
[ApiController]

public class CommentController : ControllerBase
{
    private readonly ICommentRepository _commentRepo;
    private readonly IStockRepository _stockRepo;
    
    public CommentController(ICommentRepository commentRepo, IStockRepository stockRepo)
    {
        _commentRepo = commentRepo;
        _stockRepo = stockRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        var comments = await _commentRepo.GetAllAsync();
        var commentDto = comments.Select(s => s.ToCommentDto());
        return Ok(commentDto);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        var comment = await _commentRepo.GetByIdAsync(id);

        if (comment == null)
            return NotFound();
        return Ok(comment.ToCommentDto());
    }

    [HttpPost("{id:int}")]
    public async Task<IActionResult> Create(  int stockId,CreateCommentDto commentDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        if(!await _stockRepo.StockExists(stockId))
            return BadRequest("Stock Doesnt Exist");
        
        var commentModel = commentDto.ToCommentFromCreate(stockId);
        await _commentRepo.CreateAsync(commentModel);
        return CreatedAtAction(nameof(GetById), new {id = commentModel.Id}, commentModel.ToCommentDto());
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCommentDto updateDto)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        var comment = await _commentRepo.UpdateAsync(id, updateDto.ToCommentFromUpdate(id));
        if (comment == null)
            return NotFound();
        return Ok(comment.ToCommentDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState);
        var commentModel = await _commentRepo.DeleteAsync(id);
        if (commentModel == null)
            return NotFound("Comment not found");
        return Ok(commentModel);
    }

}