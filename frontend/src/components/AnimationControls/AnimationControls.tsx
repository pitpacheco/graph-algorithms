interface Props {
    playing: boolean;
    onPlay: () => void;
    onPause: () => void;
    onStop: () => void;
    onNext: () => void;
    onPrevious: () => void;
}

export default function AnimationControls({
    playing,
    onPlay,
    onPause,
    onStop,
    onNext,
    onPrevious,
}: Props){
    return (
        <div>
            <button onClick={onPrevious}>
                ◀
            </button>
            {
                playing ?
                <button onClick={onPause}>
                    Pause
                </button>
                :
                <button onClick={onPlay}>
                    Play
                </button>
            }
            
            
            <button onClick={onStop}>
                Stop
            </button>
            <button onClick={onNext}>
                ▶
            </button>
           
        </div>
    );
}