class TypeCheck{
    public enum STATUS{
        TYPE,
        NOT_TYPE
    }
    public static STATUS is_type<T>(Type t){
        if(t == typeof(T)) return STATUS.TYPE;
        return STATUS.NOT_TYPE;
    }
}

public interface IPrint<T>{
    void print();
};

class Type1{
    public void print(){Console.WriteLine("Type1");}
}
class Type2{
    public void print(){Console.WriteLine("Type2");}
}

class Program{
    public static void Main(string[] args){
        Type1 t0 = new();
        Type1? t1 = new();
        Type2 t2 = new();
        t1!.print();
        t2.print();
        Console.WriteLine(TypeCheck.is_type<Type1>(t1.GetType()));
    }
}
