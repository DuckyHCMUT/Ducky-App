namespace DuckyApp.Business.Exceptions;

public class OrderLockedException() 
    : Exception("配送に入っている注文は、編集も削除もできません。");
