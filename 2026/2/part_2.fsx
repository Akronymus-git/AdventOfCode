let input = System.IO.File.ReadAllText "input.txt"
let tinput = "groovyyoyo"
let waypoints = "roygbv"

let mutable pos = 0
let mutable total = 0
let sorter c =
    match c with
    | 'r' -> 0
    | 'v' -> 1
    | 'b' -> 2
    | 'g' -> 3
    | 'y' -> 4
    | 'o' -> 5
    | _ -> failwith $"invalid value: {c}"
let sorted = Seq.sortBy sorter input
for c in sorted do
    let newpos = Seq.findIndex ((=) c) waypoints
    let delta = 
        if newpos > pos then
            newpos - pos
        else if newpos = pos then
            (Seq.length waypoints) 
        else
            (Seq.length waypoints) - pos + newpos
    pos <- newpos
    total <- total + delta
printfn "%d" total
