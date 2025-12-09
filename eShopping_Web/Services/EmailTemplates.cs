namespace eShopping_Web.Services
{
    public class EmailTemplates
    {
        public static string OrderSuccess(string customerName, int orderId, decimal total)
        {
            return $@"
<style>
    .mail-box {{
        font-family: Arial, sans-serif;
        background: #f7f7f7;
        padding: 20px;
    }}
    .card {{
        background: #fff;
        border-radius: 10px;
        padding: 20px;
        border: 1px solid #ddd;
    }}
    .title {{
        font-size: 20px;
        font-weight: bold;
        color: #ff6f00;
    }}
    .total {{
        font-size: 18px;
        color: #0a8f08;
        font-weight: bold;
    }}
</style>

<div class='mail-box'>
    <div class='card'>
        <div class='title'>🎉 Đặt hàng thành công!</div>
        <p>Xin chào <b>{customerName}</b>,</p>
        <p>Bạn đã đặt hàng thành công tại <b>eShopping</b>.</p>

        <p>Mã đơn hàng của bạn: <b>#{orderId}</b></p>
        <p class='total'>Tổng thanh toán: {total:N0} VNĐ</p>

        <p>Chúng tôi sẽ liên hệ sớm nhất để giao hàng.</p>
        <p>Trân trọng,</p>
        <b>eShopping Team</b>
    </div>
</div>";
        }
    }
}
