let input = 
    System.IO.File.ReadLines "input.txt"
    |> Array.ofSeq
    |> Array.map (Array.ofSeq)

let areUnequal (x, y) = x < y
let allIndices line = 
    line
    |> Seq.indexed
    |> Seq.where (fun (idx, c) -> c = '#')
    |> Seq.map fst
    |> fun x -> Seq.allPairs x x
    |> Seq.where (areUnequal)
    |> List.ofSeq
    
let mutable idx = 0
let mutable total = 0
while idx < Array.length input do
    for (s,e) in allIndices (input[idx]) do
        let coords = [(idx, s); (idx, e); (idx + e - s, s); (idx + e - s, e)]
        let isvalid func (x,y) =
            if x >= (Array.length input) || y >= (Array.length) (input[0]) then
                false
            else
                func x y
        total <- total + 
            if Seq.forall (isvalid (fun x y -> input[x][y] = '#')) coords then 
                1
            else 
                0 
    idx <- idx + 1
printfn "%d" total