let input = 
    System.IO.File.ReadLines "input.txt"
    |> Array.ofSeq
    |> Array.map (Array.ofSeq)

let areUnequal ((x1, y1),(x2, y2)) =
    let dx, dy = x2 - x1, y2 - y1 
    dx >= 0 && dy > 0

let generateCoords ((x1, y1),(x2, y2)) =
    let (dx, dy) = x2 - x1, y2 - y1
    let c3 = x1 + dx + dy, y1 + dy - dx
    let c4 = x1 + dy, y1 - dx  
    [(x1, y1); (x2, y2); c3; c4]

        
let allIndicesOfLine (idx: int, line: char seq) = 
    line
    |> Seq.indexed
    |> Seq.where (fun (idx, c) -> c = '#')
    |> Seq.map (fun x -> idx, fst x)
    |> List.ofSeq

let areValid x =
    Seq.forall (fun x -> fst x >= 0 && fst x < Array.length input && snd x >= 0 && snd x < Array.length (Array.head input)) x
     
let allIndices lines =
    lines
    |> Seq.indexed
    |> Seq.collect allIndicesOfLine
    |> fun x -> Seq.allPairs x x
    |> Seq.where areUnequal
    |> Seq.map generateCoords
    |> Seq.where areValid
    |> List.ofSeq

let cs = allIndices input

let res = 
    Seq.where (Seq.forall (fun (x,y) -> input[x][y] = '#')) cs 
    |> List.ofSeq
printfn "%d" (List.length res)