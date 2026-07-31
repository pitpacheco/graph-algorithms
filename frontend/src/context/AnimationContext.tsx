import {
    createContext,
    useContext,
    useState,
    type ReactNode
} from 'react';
import type {AnimationFrame} from '../models/AnimationFrame';

interface AnimationContextType {
    frames: AnimationFrame[];
    currentFrameIndex: number;
    isPlaying: boolean;
    speed: number;

    load: (frames: AnimationFrame[]) => void;
    play: () => void;
    pause: () => void;
    stop: () => void;

    next: () => void;
    previous: () => void;
    
    setCurrentFrameIndex: React.Dispatch<
        React.SetStateAction<number>
    >;
    setIsPlaying: React.Dispatch<
        React.SetStateAction<boolean>
    >;
    setSpeed: React.Dispatch<
        React.SetStateAction<number>
    >;
}

const AnimationContext = createContext<AnimationContextType | undefined>(undefined);

interface AnimationProviderProps {
    children: ReactNode;
}

export function AnimationProvider({
    children,
}: AnimationProviderProps){
    const [frames, setFrames] = useState<AnimationFrame[]>([]);
    const [currentFrameIndex, setCurrentFrameIndex] = useState(0);
    const [isPlaying, setIsPlaying] = useState(false);
    const [speed, setSpeed] = useState(700);

    function load(animationFrames: AnimationFrame[]) {
        setFrames(animationFrames);
        setCurrentFrameIndex(0);
        if (animationFrames.length > 0) {
            setIsPlaying(true);
        }
    }

    function play(){
        setIsPlaying(true);
    }

    function pause(){
        setIsPlaying(false);
    }

    function stop(){
        setIsPlaying(false);
        setCurrentFrameIndex(0);
    }

    function next() {
        setCurrentFrameIndex(index =>
            Math.min(index + 1, frames.length - 1)
        );
    }

    function previous(){
        setCurrentFrameIndex(index =>
            Math.max(index -1, 0)
        );
    }

    return (
        <AnimationContext.Provider value={{
            frames,
            currentFrameIndex,
            isPlaying,
            speed,

            load,
            play,
            pause,
            stop,
        
            next,
            previous,
            
            setCurrentFrameIndex,
            setIsPlaying,
            setSpeed,
        }}>
            {children}
        </AnimationContext.Provider>
    );
}

export function useAnimationContext(){
    const context = useContext(AnimationContext);
    if(!context)
        throw new Error(
            "useAnimationContext must be used inside AnimationProvider."
        )
    return context;
}
        
