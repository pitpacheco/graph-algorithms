import { useAnimationContext } from "../../context/AnimationContext";


export default function AnimationControls(){
    const {
        isPlaying,
        play,
        pause,
        stop,
        next, 
        previous,
        speed,
        setSpeed,
        frames,
        currentFrameIndex,
    } = useAnimationContext();
    return (
        <div>
            <button onClick={previous}>
                ◀
            </button>
            {
                isPlaying ?
                <button onClick={pause}>
                    Pause
                </button>
                :
                <button onClick={play}>
                    Play
                </button>
            }
            
            
            <button onClick={stop}>
                Stop
            </button>
            <button onClick={next}>
                ▶
            </button>
           <select 
                value={speed}
                onChange={(e) => setSpeed(Number(e.target.value))}
            >
                <option value={1200}>0.5x</option>
                <option value={700}>1x</option>
                <option value={300}>2x</option>
            </select>
        </div>
    );
}