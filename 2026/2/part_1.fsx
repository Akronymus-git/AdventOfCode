let input = System.IO.File.ReadAllText "input.txt"
let tinput = "obbvb"
let waypoints = "roygbv"

let mutable pos = 0
let mutable total = 0
for c in input do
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