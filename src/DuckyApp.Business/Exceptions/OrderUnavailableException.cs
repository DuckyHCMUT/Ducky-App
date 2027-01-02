namespace DuckyApp.Business.Exceptions;

public class OrderUnavailableException()
    : Exception("存在しない注文か、すでに別の配送に入っている注文があります。");
