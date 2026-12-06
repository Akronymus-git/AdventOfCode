let input = 
    System.IO.File.ReadAllLines "input.txt"
    |> Seq.map int

let result =
    input
    |> Seq.groupBy id
    |> Seq.sortBy (snd >> Seq.length)
    |> Seq.map (snd >> Seq.head)
    |> Seq.take 3
    |> Seq.reduce (*)
printfn "%d" result
