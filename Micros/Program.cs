using Micros;
public class programa
{
    static void Main()
    {
        micro m1 = new micro(10, 25, 100);
        micro m2 = new micro(10, 20, 120);
        apurados a1 = new apurados("jefe");
        claustrofobicos c1 = new claustrofobicos("empleado");
        fiacas f1 = new fiacas("jefe");
        moderados mo1 = new moderados("empleado", 10);
        obsecuentes o1 = new obsecuentes("empleado");
        o1.agregarJefe_Empleado(c1);
        m1.subirPasajero(a1);
        m1.subirPasajero(c1);
        m1.subirPasajero(f1);
        m1.subirPasajero(mo1);
        m1.subirPasajero(o1);
        Console.WriteLine(c1.esJefe());
        m1.puedeSubir(c1);
        m2.bajarPasajero(o1);
        m1.bajarPasajero(c1);
        Console.WriteLine(m2.primeroEnSubirse());
        Console.WriteLine(m1.primeroEnSubirse());
    }
}