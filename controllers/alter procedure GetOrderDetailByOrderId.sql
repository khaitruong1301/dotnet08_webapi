alter procedure GetOrderDetailByOrderId
    @OrderId nvarchar(max)   -- danh sách id, ví dụ: '1,2,3'
as
begin
    select OIN.OrderId, count(OIN.VariantId) as "TongSanPham", sum(OIN.Quantity) as "TongSoLuong", (
        select OI.OrderId, OI.VariantId, OI.Quantity, OI.UnitPrice
        from OrderItems OI
        where OI.OrderId = OIN.OrderId
        for json path
    ) as OrderDetail
    from OrderItems OIN
    where OIN.OrderId in (
        select try_cast(value as int)
        from string_split(@OrderId, ',')
    )
    group by OIN.OrderId
end

exec GetOrderDetailByOrderId @OrderId = '2,3,4'





