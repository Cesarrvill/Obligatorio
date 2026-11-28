namespace Obligatorio.Dominio.Entidades
{
    public class LineaContratacion
    {
  
            private int aId;
            private int aCantidad;
            private Equipamiento aEquipamiento;
            private decimal aSubTotal;
            private decimal aSaldoPendiente;


        public int Id { get { return aId; } set { aId = value; } }
        public int Cantidad { get { return aCantidad; } set { aCantidad = value; } }
        public Equipamiento Equipamiento { get { return aEquipamiento; } set { aEquipamiento = value; } }
        public decimal SubTotal { get { return aSubTotal; } set { aSubTotal = value; } }
        public decimal SaldoPendiente { get { return aSaldoPendiente; } set { aSaldoPendiente = value; } }

        public LineaContratacion( int pId,Equipamiento pEquipamiento,int pCantidad,decimal pSubTotal,decimal pSaldoPendiente)
        {
            aId = pId;
            aEquipamiento = pEquipamiento;
            aCantidad = pCantidad;
            aSubTotal = pSubTotal;
            aSaldoPendiente = pSaldoPendiente;
        }
    }
}
