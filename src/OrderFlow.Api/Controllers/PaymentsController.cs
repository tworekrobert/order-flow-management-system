using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application.Common.Interfaces;
using OrderFlow.Application.Payments.Commands.CreatePayment;
using OrderFlow.Application.Payments.Commands.FailPayment;
using OrderFlow.Application.Payments.Commands.RefundPayment;
using OrderFlow.Application.Payments.Commands.SucceedPayment;
using OrderFlow.Application.Payments.DTOs;
using OrderFlow.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public PaymentsController(IMediator mediator, IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _db = db;
        _currentUser = currentUser;
    }

    [HttpPost("orders/{orderId:guid}/payments")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<PaymentDto>> Create(Guid orderId, [FromBody] CreatePaymentRequest request, CancellationToken ct)
    {
        await EnsureCanAccessOrderAsync(orderId, ct);

        var payment = await _mediator.Send(new CreatePaymentCommand(orderId, request.ProviderReference, _currentUser.UserId), ct);
        return CreatedAtAction(nameof(GetById), new { paymentId = payment.Id }, payment);
    }

    [HttpGet("payments/{paymentId:guid}")]
    public async Task<ActionResult<PaymentDto>> GetById(Guid paymentId, CancellationToken ct)
    {
        var payment = await _db.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.Id == paymentId, ct)
            ?? throw new KeyNotFoundException($"Payment '{paymentId}' not found.");

        await EnsureCanAccessOrderAsync(payment.OrderId, ct);
        return Ok(new PaymentDto(payment.Id, payment.OrderId, payment.Status, payment.Amount.Amount, payment.ProviderReference, payment.CreatedAtUtc, payment.ConfirmedAtUtc));
    }

    [HttpPost("payments/{paymentId:guid}/succeed")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<PaymentDto>> Succeed(Guid paymentId, CancellationToken ct)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == paymentId, ct)
            ?? throw new KeyNotFoundException($"Payment '{paymentId}' not found.");
        await EnsureCanAccessOrderAsync(payment.OrderId, ct);

        return Ok(await _mediator.Send(new SucceedPaymentCommand(paymentId, _currentUser.UserId), ct));
    }

    [HttpPost("payments/{paymentId:guid}/fail")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<PaymentDto>> Fail(Guid paymentId, CancellationToken ct)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == paymentId, ct)
            ?? throw new KeyNotFoundException($"Payment '{paymentId}' not found.");
        await EnsureCanAccessOrderAsync(payment.OrderId, ct);

        return Ok(await _mediator.Send(new FailPaymentCommand(paymentId, _currentUser.UserId), ct));
    }

    [HttpPost("payments/{paymentId:guid}/refund")]
    [Authorize(Policy = "CanViewReports")]
    public async Task<ActionResult<PaymentDto>> Refund(Guid paymentId, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new RefundPaymentCommand(paymentId, _currentUser.UserId), ct));
    }

    private async Task EnsureCanAccessOrderAsync(Guid orderId, CancellationToken ct)
    {
        if (_currentUser.Role != UserRole.Customer)
            return;

        var currentUserId = _currentUser.UserId ?? throw new UnauthorizedAccessException("Current user id claim is missing.");
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct)
            ?? throw new KeyNotFoundException($"Order '{orderId}' not found.");
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == order.CustomerId, ct);

        if (customer?.UserId != currentUserId)
            throw new UnauthorizedAccessException("Customer cannot access another customer's payment.");
    }
}

public sealed record CreatePaymentRequest([MaxLength(128)] string? ProviderReference);
