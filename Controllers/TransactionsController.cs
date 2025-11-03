using Expenses.API.Data;
using Expenses.API.Data.Services;
using Expenses.API.Dtos;
using Expenses.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Expenses.API.Controllers;
[Route("api/[controller]")]
[ApiController]
[EnableCors("AllowAll")]
public class TransactionsController(ITransactionsService transactionService) : ControllerBase
{

    [HttpGet]
    public IActionResult GetAll()
    {
        var allTransactions = transactionService.GetAll();
        return Ok(allTransactions);
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var trasactionDb = transactionService.GetById(id);
        if(trasactionDb == null)
        {
            return NotFound();
        }

        return Ok(trasactionDb);
    }

    [HttpPost]
    public IActionResult CreateTransaction([FromBody]PostTransactionDto payload)
    {
        var newTransaction = transactionService.Add(payload);

        return Ok(newTransaction);
    }


    [HttpPut("Update/{id}")]
    public IActionResult Updatetransaction(int id, [FromBody] PutTransactionDto payload)
    {
        var updatedTransaction = transactionService.Update(id, payload);
        if(updatedTransaction == null)
            return NotFound();

        return Ok(updatedTransaction);

    }

    [HttpDelete("Delete/{id}")]
    public IActionResult DeleteTransaction(int id)
    {
        transactionService.Delete(id);
        return Ok(); 

    }
}
