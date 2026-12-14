using Discount.Grpc.Data;
using Grpc.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Services;

public partial class DiscountService(DiscountContext dbContext, ILogger<DiscountService> logger)
    : DiscountProtoService.DiscountProtoServiceBase
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Created coupon {CouponId}")]
    private static partial void LogCouponCreated(ILogger logger, int couponId);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Updated coupon {CouponId}")]
    private static partial void LogCouponUpdated(ILogger logger, int couponId);

    public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        var coupon = await dbContext.Coupons.FirstOrDefaultAsync(c => c.ProductName == request.ProductName);

        if (coupon == null)
            return new CouponModel { ProductName = "No Discount", Amount = 0, Description = "No Discount Available" };

        var temp = coupon.Adapt<CouponModel>();
        return temp;
    }

    public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        var coupon = request.Coupon.Adapt<Models.Coupon>() ??
                     throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid request object."));
        dbContext.Coupons.Add(coupon);
        await dbContext.SaveChangesAsync();
        LogCouponCreated(logger, coupon.Id);
        return coupon.Adapt<CouponModel>();
    }

    public override async Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        var coupon = request.Coupon.Adapt<Models.Coupon>() ??
                     throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid request object."));
        dbContext.Coupons.Update(coupon);
        await dbContext.SaveChangesAsync();
        LogCouponUpdated(logger, coupon.Id);
        return coupon.Adapt<CouponModel>();
    }

    public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request,
        ServerCallContext context)
    {
        var coupon = await dbContext.Coupons.Where(c => c.ProductName == request.ProductName).FirstOrDefaultAsync() ?? throw new RpcException(new Status(StatusCode.NotFound,
                $"Discount with ProductName={request.ProductName} is not found."));
        dbContext.Coupons.Remove(coupon);
        await dbContext.SaveChangesAsync();
        return new DeleteDiscountResponse { Success = true };
    }
}