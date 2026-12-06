let mapOperation (op: string): (string -> string) =
    if op.Contains("->") then
        let s = op.Split("->")
        fun number -> number.Replace(s[0], s[1])
    else if op.StartsWith("*") then
        let n = op.Replace("*","")
        fun (x: string) -> 
            if x = "0" then
                "0"
            else
                let newVal = 
                    (int(x)) * (int(n))
                    |> fun y -> y.ToString()
                if newVal.Length > 4 then
                    x
                else
                    newVal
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
            let newVal = 
                int(x)
                |> fun y -> System.Convert.ToString(y, 8)
            if newVal.Length > 4 then
                x
            else
                newVal
    else
        fun x ->
            if x = "0" then
                op
            else 
                let newVal = x + op
                if newVal.Length > 4 then
                    x
                else
                    newVal
    

let operations = 
    System.IO.File.ReadAllText "input.txt"
    |> fun x -> x.Split(" ")
    |> Array.map (fun x -> x.Replace("[","").Replace("]","") |> mapOperation)

let applyAllOps ops str =
    Array.map (fun x -> x str) ops
    |> Array.distinct

let mutable opsToCheck = [|"0"|]
let mutable results = opsToCheck

while not (Array.isEmpty opsToCheck) do
    results <- 
        Array.append results opsToCheck
        |> Array.distinct
    opsToCheck <-
        Array.collect (applyAllOps operations) opsToCheck
        |> Array.except results

results
|> Array.sumBy int
|> printfn "%d"
