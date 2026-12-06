let mapD (from:string) (``to``:string) (number: string) =
    number.Replace(from, ``to``)

let mapOperation (op: string): (string -> string) =
    if op.Contains("->") then
        let s = op.Split("->")
        mapD (s[0]) (s[1])
    else if op.StartsWith("*") then
        let n = op.Replace("*","")
        fun (x: string) -> 
            if x = "0" then
                "0"
            else
                (int(x), int(n))
                ||> (*)
                |> fun y -> y.ToString()
    else if op.StartsWith("/") then
        let n = op.Replace("/","")
        fun (x: string) -> 
            (int(x), int(n))
            ||> fun x y -> x / y
            |> fun y -> y.ToString()
    else if op = "bksp" then
        fun (x: string) -> 
            if x.Length > 1 then
                x.Remove(x.Length - 1)
            else
                "0"
    else if op = "oct" then
        fun x -> 
            int(x)
            |> fun y -> System.Convert.ToString(y, 8)
    else
        fun x ->
            if x = "0" then
                op
            else 
                x + op    
    

let operations = 
    System.IO.File.ReadLines "input.txt"
    |> Seq.head
    |> fun x -> x.Split(" ")
    |> Seq.map (fun x -> x.Replace("[","").Replace("]","") |> mapOperation)
    |> List.ofSeq

let applyAllOps ops str =
    Seq.map (fun x -> x str) ops
    |> Seq.distinct

let mutable ops = seq(["0"])


for _ in 1..3 do
    let newOps = Seq.collect (applyAllOps operations) ops 
    ops <-
        Seq.append ops newOps
        |> Seq.distinct

List.ofSeq ops
|> List.map int
|> List.distinct
|> List.sum
|> printfn "%d"
