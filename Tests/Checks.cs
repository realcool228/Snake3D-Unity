using System;
using System.Collections.Generic;
using System.Linq;
using Orchard;
using static Orchard.Round;

class Checks
{
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
    }

    static Round Setup(params int[] cells)
    {
        var r = new Round(new Random(5));
        var b = (List<int>)r.Body;
        b.Clear();
        b.AddRange(cells);
        return r;
    }

    static void Main()
    {
        var r = new Round(new Random(5));
        r.Turn(West);
        for(int i=0;i<4;i++) r.Step();
        Check(r.Body.Take(3).SequenceEqual(new[]{12,17,16}), "east portal / reversal");
        r.Step();
        Check(r.Body[2]==17, "portal follow");
        r = Setup(18,19,20);
        r.Turn(South);
        r.Turn(West);
        r.Step();
        r.Step();
        Check(r.Body[0]==17 && r.Direction==West, "west portal");
        r = Setup(17,16,15,14,13,12);
        r.Step();
        Check(r.Status==State.Lost, "occupied exit");
        r = Setup(14,8,9,15,21);
        r.Step();
        Check(r.Status==State.Lost, "self");
        r = Setup(11,10,9);
        r.Step();
        r.Turn(North);
        r.Step();
        Check(r.Status==State.Lost && r.Body[0]==11, "wall and stop");

        // Follow a Hamiltonian cycle so every legal fruit is eventually collected.
        for(int seed=0;seed<1000;seed++)
        {
            r=new Round(new Random(seed));
            for(int t=0;t<600 && r.Status==State.Playing;t++)
            {
                int i=r.Body[0], x=i%6, y=i/6, f=r.Fruit, score=r.Score;
                Check(f>=0 && f<36 && f!=12 && f!=17 && !r.Body.Contains(f),"spawn");
                int d = x==0 ? (y==0 ? East : South) :
                        y%2==0 ? (x==5 ? North : East) :
                        (x==1 && y!=5 ? North : West);
                r.Turn(d);
                r.Step();
                Check(r.Score==score+(r.Body[0]==f?1:0),"growth");
            }
            int head=r.Body[0];
            r.Step();
            Check(r.Status==State.Won && r.Score==15 && r.Body[0]==head,"win and stop");
        }
        Console.WriteLine("OK: collisions, portals, input queue, 1000 wins");
    }
}
