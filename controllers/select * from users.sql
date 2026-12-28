select * from users

select *
from users
where fullname like 'Test%'

select *
from users
where fullname like '%My'

select *
from users
where fullname like '%s%'

select *
from users
where fullname like 'N____n %'


select *
from users
order by fullname desc



select top 10 *
from users


/*Phân trang*/

declare @PageNumber int = 3
declare @PageSize int = 10

select *
from orders
order by Id
offset (@PageNumber - 1) * @PageSize rows
fetch next @PageSize rows only


declare @PageNumber int = 3
declare @PageSize int = 10
SELECT Id, BuyerId, TotalAmount, CreatedAt, Alias, AdditionalData, Deleted FROM Orders ORDER BY Id OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY


/*
    Cho biết mỗi đơn hàng có bao nhiêu sản phẩm (OrderId, VariantId)

*/

select OIN.OrderId, count(OIN.VariantId) as "TongSanPham", sum(OIN.quantity) as "TongSoLuong", (
    select OI.OrderID,VariantId,Quantity,UnitPrice
    from OrderItems OI
    where OIN.OrderId = OI.OrderId for json path
) as OrderDetail
from OrderItems OIN
group by OIN.OrderId
having COUNT(OIN.VariantId) < 3




/*
    Tốc độ câu truy vấn phụ thuộc vào chiến lược truy vấn và cách sử dụng chỉ mục (index) trên các bảng liên quan.
*/



create procedure GetOrderDetailByOrderId
    @OrderId int
as
begin
    select OIN.OrderId, count(OIN.VariantId) as "TongSanPham", sum(OIN.quantity) as "TongSoLuong", (
    select OI.OrderID,VariantId,Quantity,UnitPrice
    from OrderItems OI
    where OIN.OrderId = OI.OrderId for json path
) as OrderDetail
from OrderItems OIN
WHERE OIN.OrderId = @OrderId
group by OIN.OrderId
having COUNT(OIN.VariantId) < 3
end


exec GetOrderDetailByOrderId @OrderId = 1

