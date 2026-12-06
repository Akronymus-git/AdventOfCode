let input = 
    System.IO.File.ReadLines "input.txt"
    |> List.ofSeq
    |> List.map (List.ofSeq)

let checkWithSize line size =
    let folder state v =
        if v = '?' then 
            state
        else if state = '?' || state = v then 
            v 
        else 
            'x'
    List.chunkBySize size line
    |> List.map (fun x -> x @ List.replicate (size - Seq.length x) '?') 
    |> List.transpose
    |> fun x -> x, List.forall (fun skips -> (List.fold folder '?' skips) <> 'x') x 

let getSize code =
    Seq.unfold (fun idx -> (idx, idx + 1) |> Some) 1
    |> Seq.skipWhile ((checkWithSize code) >> snd >> not)
    |> Seq.head

let res = 
    List.map getSize input
    |> List.sum

printfn $"{res}"